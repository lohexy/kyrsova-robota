using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EquipmentAccountingWeb.Models;
using System.Linq;
using EquipmentAccountingWeb.Data;

namespace EquipmentAccountingWeb.Controllers
{
    [Authorize]
    public class ClassroomController : Controller
    {
        private readonly InventoryContext _db;

        public ClassroomController(InventoryContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            // Беремо всі аудиторії і шукаємо для кожної її обладнання
            var viewModels = _db.Classrooms
                .Select(c => new ClassroomViewModel
                {
                    Number = c.Number,
                    Description = c.Description,
                    Equipments = _db.Equipments.Where(e => e.ClassroomNumber == c.Number).ToList()
                })
                .OrderBy(c => c.Number)
                .ToList();

            return View(viewModels);
        }

        [HttpPost]
        public IActionResult Create(string Number, string Description)
        {
            // Перевіряємо, чи передали номер і чи немає вже такої аудиторії
            if (!string.IsNullOrEmpty(Number) && !_db.Classrooms.Any(c => c.Number == Number))
            {
                _db.Classrooms.Add(new Classroom 
                { 
                    Number = Number, 
                    Description = Description 
                });
                
                // Зберігаємо у JSON!
                _db.SaveData();
            }

            return RedirectToAction("Index");
        }
    }
}