using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using EquipmentAccountingWeb.Models;

namespace EquipmentAccountingWeb.Data;

public class InventoryContext 
{
    private static InventoryContext _instance;
    private static readonly string FilePath = "inventory_persistence.json";

    public List<Equipment> Equipments { get; set; } = new List<Equipment>();
    
    public List<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

    public List<Classroom> Classrooms { get; set; } = new List<Classroom>();  

    public List<User> Users { get; set; } = new List<User>
    {
        new User { Login = "admin", Password = "123", FullName = "Андрій (Адмін)", Role = UserRole.Admin },
        new User { Login = "mvo", Password = "123", FullName = "Сергій (МВО)", Role = UserRole.ResponsiblePerson },
        new User { Login = "user", Password = "123", FullName = "Викладач", Role = UserRole.Viewer }
    };

    private InventoryContext() 
    { 
        LoadData();
    }

    public static InventoryContext Instance => _instance ??= new InventoryContext();

    public void SaveData()
    {
        try
        {
            var dataToSave = new
            {
                Equipments,
                ActivityLogs,
                Users,
                Classrooms
            };

            var options = new JsonSerializerOptions 
            { 
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
            };

            string jsonString = JsonSerializer.Serialize(dataToSave, options);
            File.WriteAllText(FilePath, jsonString);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при збереженні: {ex.Message}");
        }
    }

    public void LoadData()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string jsonString = File.ReadAllText(FilePath);
                var savedData = JsonSerializer.Deserialize<PersistenceWrapper>(jsonString);

                if (savedData != null)
                {
                    if (savedData.Equipments != null) Equipments = savedData.Equipments;
                    if (savedData.ActivityLogs != null) ActivityLogs = savedData.ActivityLogs;
                    if (savedData.Classrooms != null) Classrooms = savedData.Classrooms;
                    if (savedData.Users != null && savedData.Users.Count > 0) 
                    {
                        Users = savedData.Users;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при завантаженні: {ex.Message}");
        }
    }

    private class PersistenceWrapper
    {
        public List<Equipment> Equipments { get; set; }
        public List<ActivityLog> ActivityLogs { get; set; }
        public List<User> Users { get; set; }
        public List<Classroom> Classrooms { get; set; }
  
    }
}