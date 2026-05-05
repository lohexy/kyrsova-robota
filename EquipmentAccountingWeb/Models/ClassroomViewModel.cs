using System.Collections.Generic;

namespace EquipmentAccountingWeb.Models
{
    public class ClassroomViewModel
    {
        public string Number { get; set; }
        public string Description { get; set; }
        public List<Equipment> Equipments { get; set; } = new List<Equipment>();
    }
}