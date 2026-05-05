using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Data;
using EquipmentAccountingWeb.Models;
using EquipmentAccountingWeb.Services;
using ClosedXML.Excel;
using System.Linq;
using System.IO;
using System;

namespace EquipmentAccountingWeb.Controllers;

[Authorize]
public class EquipmentController : Controller
{
    private readonly InventoryService _inventoryService = new InventoryService();
    private readonly InventoryContext _db = InventoryContext.Instance;
    private readonly InventoryService _service;

    public EquipmentController(InventoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index(string searchString, string statusFilter)
    {
        ViewData["CurrentSearch"] = searchString;
        ViewData["CurrentFilter"] = statusFilter;

        var equipments = _db.Equipments.AsEnumerable();

        if (!string.IsNullOrEmpty(searchString))
        {
            searchString = searchString.ToLower();
            equipments = equipments.Where(e => 
                (e.Name != null && e.Name.ToLower().Contains(searchString)) ||
                (e.InventoryNumber != null && e.InventoryNumber.ToLower().Contains(searchString)) ||
                (e.ClassroomNumber != null && e.ClassroomNumber.ToLower().Contains(searchString))
            );
        }

        if (!string.IsNullOrEmpty(statusFilter))
        {
            if (Enum.TryParse<EquipmentStatus>(statusFilter, out var parsedStatus))
            {
                equipments = equipments.Where(e => e.Status == parsedStatus);
            }
        }

        return View(equipments.ToList());
    }

    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        var item = _db.Equipments.FirstOrDefault(e => e.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    public IActionResult Edit(Equipment model)
    {
        _service.UpdateEquipment(model);

        if (!string.IsNullOrEmpty(model.ClassroomNumber))
        {
            if (!_db.Classrooms.Any(c => c.Number == model.ClassroomNumber))
            {
                _db.Classrooms.Add(new Classroom 
                { 
                    Number = model.ClassroomNumber, 
                    Description = "Додано автоматично при редагуванні" 
                });
            }
        }

        InventoryContext.Instance.ActivityLogs.Add(new ActivityLog
        {
            Action = "Редагування",
            Description = $"Оновлено дані обладнання: {model.Name}",
            EquipmentId = model.Id,
            EquipmentName = model.Name,
            InventoryNumber = model.InventoryNumber,
            UserName = User.Identity?.Name ?? "Невідомий"
        });
        
        InventoryContext.Instance.SaveData();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,ResponsiblePerson")]
    [HttpGet]
    public IActionResult AddEquipment()
    {
        return View(); 
    }

    [Authorize(Roles = "Admin,ResponsiblePerson")]
    [HttpPost]
    public IActionResult AddEquipment(string typePrefix, string name, string classroomNumber, EquipmentStatus status)
    {
        int count = _db.Equipments.Count(e => e.InventoryNumber != null && e.InventoryNumber.StartsWith(typePrefix)) + 1;
        string generatedNumber = $"{typePrefix}-{count:D3}";

        Equipment newItem = typePrefix switch
        {
            "PC" => new Computer(),
        "LTP" => new Laptop(),
        "PRT" => new Printer(),
        "PRJ" => new Projector(),
        "TV" => new TV(),
        "OTH" => new OtherEquipment(),
        _ => new Computer()
        };

        newItem.Name = name;
        newItem.InventoryNumber = generatedNumber;
        newItem.ClassroomNumber = classroomNumber;
        newItem.Status = status;

        _inventoryService.AddEquipment(newItem);

        if (!string.IsNullOrEmpty(newItem.ClassroomNumber))
        {
            if (!_db.Classrooms.Any(c => c.Number == newItem.ClassroomNumber))
            {
                _db.Classrooms.Add(new Classroom 
                { 
                    Number = newItem.ClassroomNumber, 
                    Description = "Додано автоматично при створенні обладнання" 
                });
            }
        }
        
        InventoryContext.Instance.ActivityLogs.Add(new ActivityLog
        {
            Action = "Нове обладнання",
            Description = $"Додано {newItem.Name} (Інв. №: {newItem.InventoryNumber}) в аудиторію {(string.IsNullOrEmpty(newItem.ClassroomNumber) ? "Не вказано" : newItem.ClassroomNumber)}",
            EquipmentId = newItem.Id,
            EquipmentName = newItem.Name,
            InventoryNumber = newItem.InventoryNumber,
            UserName = User.Identity?.Name ?? "Невідомий"
        });

        InventoryContext.Instance.SaveData();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin,ResponsiblePerson")]
    [HttpPost]
    public IActionResult UpdateStatus(Guid id, EquipmentStatus newStatus)
    {
        var item = _db.Equipments.FirstOrDefault(e => e.Id == id);
        if (item != null)
        {
            var oldStatus = item.Status;
            item.Status = newStatus;

            InventoryContext.Instance.ActivityLogs.Add(new ActivityLog
            {
                Action = "Зміна статусу",
                Description = $"Статус змінено з {oldStatus} на {newStatus} для {item.Name}",
                EquipmentId = item.Id,
                EquipmentName = item.Name,
                InventoryNumber = item.InventoryNumber,
                UserName = User.Identity?.Name ?? "Невідомий"
            });
        }

        InventoryContext.Instance.SaveData();
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult ExportToExcel()
    {
        var equipmentList = _db.Equipments; 

        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Інвентаризація");
            var currentRow = 1;

            worksheet.Cell(currentRow, 1).Value = "Інвентарний номер";
            worksheet.Cell(currentRow, 2).Value = "Назва обладнання";
            worksheet.Cell(currentRow, 3).Value = "Аудиторія";
            worksheet.Cell(currentRow, 4).Value = "Статус";
            worksheet.Row(1).Style.Font.Bold = true;

            foreach (var item in equipmentList)
            {
                currentRow++;
                worksheet.Cell(currentRow, 1).Value = item.InventoryNumber;
                worksheet.Cell(currentRow, 2).Value = item.Name;
                worksheet.Cell(currentRow, 3).Value = item.ClassroomNumber;
                
                string statusText = item.Status switch {
                    EquipmentStatus.Active => "Активне",
                    EquipmentStatus.InRepair => "Потребує перевірки / В ремонті",
                    EquipmentStatus.WrittenOff => "Списане",
                    _ => "Невідомо"
                };
                worksheet.Cell(currentRow, 4).Value = statusText;
            }

            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "EquipmentReport.xlsx");
            }
        }
    }
}