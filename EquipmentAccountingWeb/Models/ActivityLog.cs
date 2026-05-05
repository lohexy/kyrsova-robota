namespace EquipmentAccountingWeb.Models;

public class ActivityLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string Action { get; set; } 
    
    public string Description { get; set; } 
    
    public DateTime ChangeDate { get; set; } = DateTime.Now;

    public Guid? EquipmentId { get; set; }
    
    public string? EquipmentName { get; set; } 
    public string? InventoryNumber { get; set; }
    
    public string UserName { get; set; } = "Адміністратор";
}