using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Models;
using System.Linq;
using System.Text;
using System;
using EquipmentAccountingWeb.Data; 

namespace EquipmentAccountingWeb.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly InventoryContext _db;

        public ReportController(InventoryContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var allEquipment = _db.Equipments.ToList();

            int total = allEquipment.Count;
            int active = allEquipment.Count(e => e.Status == EquipmentStatus.Active);
            int inRepair = allEquipment.Count(e => e.Status == EquipmentStatus.InRepair);
            int writtenOff = allEquipment.Count(e => e.Status == EquipmentStatus.WrittenOff);

            ViewBag.TotalCount = total;
            ViewBag.ActiveCount = active;
            ViewBag.InRepairCount = inRepair;
            ViewBag.WrittenOffCount = writtenOff;

            ViewBag.ActivePct = total > 0 ? (active * 100 / total) : 0;
            ViewBag.InRepairPct = total > 0 ? (inRepair * 100 / total) : 0;
            ViewBag.WrittenOffPct = total > 0 ? (writtenOff * 100 / total) : 0;

            ViewBag.Classrooms = allEquipment
                .Where(e => !string.IsNullOrEmpty(e.ClassroomNumber))
                .Select(e => e.ClassroomNumber)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            var roomStats = allEquipment
                .Where(e => !string.IsNullOrEmpty(e.ClassroomNumber))
                .GroupBy(e => e.ClassroomNumber)
                .Select(g => new { Room = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(7)
                .ToList();

            ViewBag.ChartRooms = roomStats.Select(r => r.Room).ToArray();
            ViewBag.ChartCounts = roomStats.Select(r => r.Count).ToArray();

            return View(allEquipment.OrderBy(e => e.ClassroomNumber).ToList());
        }

        public IActionResult ExportFilteredCsv(List<string> statusFilter, List<string> classroomFilter, List<string> typeFilter)
        {
            var query = _db.Equipments.AsEnumerable();

            if (statusFilter != null && statusFilter.Any())
            {
                query = query.Where(e => statusFilter.Contains(e.Status.ToString()));
            }

            if (classroomFilter != null && classroomFilter.Any())
            {
                query = query.Where(e => classroomFilter.Contains(e.ClassroomNumber));
            }

            if (typeFilter != null && typeFilter.Any())
            {
                query = query.Where(e => typeFilter.Contains(e.GetType().Name));
            }

            var filteredEquipment = query.OrderBy(e => e.ClassroomNumber).ToList();
            
            var builder = new StringBuilder();
            builder.Append('\uFEFF'); // BOM для Excel
            
            builder.AppendLine($"Звіт згенеровано:;{DateTime.Now:dd.MM.yyyy HH:mm}");
            builder.AppendLine("Інвентарний номер;Категорія;Назва;Аудиторія;Статус;Дата обслуговування");

            foreach (var item in filteredEquipment)
            {
                var statusStr = item.Status switch {
                    EquipmentStatus.Active => "Справне",
                    EquipmentStatus.InRepair => "В ремонті",
                    EquipmentStatus.WrittenOff => "Списано",
                    _ => "Невідомо"
                };

                var dateStr = item.NextMaintenanceDate?.ToString("dd.MM.yyyy") ?? "—";
                
                var typeStr = item.GetType().Name switch {
                    "Computer" => "Комп'ютер",
                    "Printer" => "Принтер",
                    "TV" => "Монітор/ТВ",
                    "Projector" => "Проектор",
                    _ => "Інше"
                };

                builder.AppendLine($"{item.InventoryNumber};{typeStr};{item.Name};{item.ClassroomNumber};{statusStr};{dateStr}");
            }

            return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", $"Звіт_{DateTime.Now:dd_MM_yyyy_HHmm}.csv");
        }
    }
}