using System.Text.Json.Serialization;   

namespace EquipmentAccountingWeb.Models;


public enum EquipmentStatus { Active, InRepair, WrittenOff }

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Computer), "computer")]
[JsonDerivedType(typeof(Laptop), "laptop")]
[JsonDerivedType(typeof(Printer), "printer")]
[JsonDerivedType(typeof(Projector), "projector")]
[JsonDerivedType(typeof(TV), "tv")]
[JsonDerivedType(typeof(OtherEquipment), "other")]
public abstract class Equipment 
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; }
    public string InventoryNumber { get; set; }
    public EquipmentStatus Status { get; set; } = EquipmentStatus.Active;
    public string ClassroomNumber { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public string? RepairNotes { get; set; }

    public Equipment() 
    { 
    }
}

public class Computer : Equipment { }
public class Projector : Equipment { }
public class Printer : Equipment { }
public class TV : Equipment { }
public class Laptop : Equipment { }
public class OtherEquipment : Equipment { }