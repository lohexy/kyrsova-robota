using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Data;
using EquipmentAccountingWeb.Models;

namespace EquipmentAccountingWeb.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly InventoryContext _db = InventoryContext.Instance;

    public IActionResult Index()
    {
        var db = InventoryContext.Instance;
        var equipments = db.Equipments.ToList();

        ViewBag.TotalCount = equipments.Count;
        ViewBag.ActiveCount = equipments.Count(e => e.Status == EquipmentStatus.Active);
        ViewBag.InRepairCount = equipments.Count(e => e.Status == EquipmentStatus.InRepair);
        ViewBag.WrittenOffCount = equipments.Count(e => e.Status == EquipmentStatus.WrittenOff);
        ViewBag.UsersCount = db.Users.Count;

        var currentMonthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        ViewBag.AddedThisMonth = db.ActivityLogs
            .Count(l => l.Action == "Нове обладнання" && l.ChangeDate >= currentMonthStart);

        ViewBag.RecentActivities = db.ActivityLogs
            .OrderByDescending(l => l.ChangeDate)
            .Take(5)
            .ToList();

        ViewBag.Total = equipments.Count; 

        ViewBag.Computers = equipments.OfType<Computer>().Count();
        ViewBag.Laptops = equipments.OfType<Laptop>().Count();
        ViewBag.Projectors = equipments.OfType<Projector>().Count();
        ViewBag.Printers = equipments.OfType<Printer>().Count();
        ViewBag.TVs = equipments.OfType<TV>().Count();
        ViewBag.Others = equipments.OfType<OtherEquipment>().Count();

        ViewBag.Active = ViewBag.ActiveCount;
        ViewBag.InRepair = ViewBag.InRepairCount;
        ViewBag.WrittenOff = ViewBag.WrittenOffCount;

        ViewBag.ProblemItems = equipments
            .Where(e => e.Status == EquipmentStatus.InRepair || e.Status == EquipmentStatus.WrittenOff)
            .Take(5)
            .ToList();

        ViewBag.UpcomingMaintenance = equipments
            .Where(e => e.NextMaintenanceDate != null && e.NextMaintenanceDate >= DateTime.Today)
            .OrderBy(e => e.NextMaintenanceDate)
            .Take(5)
            .ToList();

        return View(equipments);
    }
}