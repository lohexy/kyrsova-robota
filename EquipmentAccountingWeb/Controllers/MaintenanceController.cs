using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Models;
using System.Linq;
using System;
using EquipmentAccountingWeb.Data; 

namespace EquipmentAccountingWeb.Controllers
{
    [Authorize(Roles = "Admin, ResponsiblePerson, Viewer")]
    public class MaintenanceController : Controller
    {
        private readonly InventoryContext _db;

        public MaintenanceController(InventoryContext db)
        {
            _db = db;
        }

       [HttpGet]
public IActionResult Index()
{
    var maintenanceList = _db.Equipments
        .Where(e => e.Status == EquipmentAccountingWeb.Models.EquipmentStatus.InRepair 
                 || e.NextMaintenanceDate != null)
        .ToList();

    return View(maintenanceList);
}
        public IActionResult Edit(Guid? id)
        {
            if (id == null || id == Guid.Empty) return NotFound();

            var equipment = _db.Equipments.FirstOrDefault(e => e.Id == id);
            
            if (equipment == null) return NotFound();

            return View(equipment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, Equipment obj)
        {
            var objFromDb = _db.Equipments.FirstOrDefault(e => e.Id == id);
            
            if (objFromDb == null) return NotFound();

            objFromDb.Status = obj.Status;
            objFromDb.NextMaintenanceDate = obj.NextMaintenanceDate;
            objFromDb.RepairNotes = obj.RepairNotes;
            
            TempData["Success"] = "Дані про ремонт успішно оновлено!";
            
            InventoryContext.Instance.SaveData();
            return RedirectToAction("Index");
        }
        
        public IActionResult Schedule()
        {
            var availableEquipment = _db.Equipments
                .Where(e => e.Status == EquipmentStatus.Active)
                .OrderBy(e => e.Name)
                .ToList();

            ViewBag.EquipmentList = availableEquipment;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Schedule(Guid equipmentId, DateTime nextMaintenanceDate, string? repairNotes)
        {
            var item = _db.Equipments.FirstOrDefault(e => e.Id == equipmentId);
            
            if (item != null)
            {
                item.NextMaintenanceDate = nextMaintenanceDate;
                item.RepairNotes = repairNotes;
                
                TempData["Success"] = $"Перевірку для {item.Name} успішно заплановано!";
            }
            
            InventoryContext.Instance.SaveData();
            return RedirectToAction("Index");
        }

[HttpGet]
public IActionResult Complete(Guid id)
{
    var equipment = _db.Equipments.FirstOrDefault(e => e.Id == id);
    if (equipment == null)
    {
        return NotFound();
    }
    
    return View(equipment);
}

[HttpPost]
public IActionResult Complete(Equipment model)
{
    var equipment = _db.Equipments.FirstOrDefault(e => e.Id == model.Id);
    if (equipment == null)
    {
        return NotFound();
    }

    equipment.Status = model.Status;
    
    equipment.RepairNotes = model.RepairNotes;

    if (model.Status == EquipmentAccountingWeb.Models.EquipmentStatus.Active)
    {
        equipment.NextMaintenanceDate = null;
    }

    return RedirectToAction(nameof(Index));
}
    }


    


        
}