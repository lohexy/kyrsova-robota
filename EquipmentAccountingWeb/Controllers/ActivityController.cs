using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Data;
using System.Linq;

namespace EquipmentAccountingWeb.Controllers
{
    [Authorize]
    public class ActivityController : Controller
    {
        public IActionResult Index()
        {
            var logs = InventoryContext.Instance.ActivityLogs
                .OrderByDescending(l => l.ChangeDate)
                .ToList();

            return View(logs);
        }
    }
}