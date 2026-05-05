using Xunit;
using EquipmentAccountingWeb.Models;
using EquipmentAccountingWeb.Data;
using System;

namespace EquipmentAccountingTests
{
    // 💡 ЗМІНИЛИ НАЗВУ КЛАСУ НА ModelTests
    public class ModelTests 
    {
        // --- ТЕСТИ ДЛЯ МОДЕЛЕЙ ---

        [Fact]
        public void Equipment_Properties_AssignedCorrectly()
        {
            // Arrange & Act
            var equipment = new Equipment 
            { 
                Id = Guid.NewGuid(),
                Name = "Проектор Epson", 
                InventoryNumber = "PRJ-1024" 
            };

            // Assert
            Assert.Equal("Проектор Epson", equipment.Name);
            Assert.Equal("PRJ-1024", equipment.InventoryNumber);
        }

        [Fact]
        public void User_Properties_AssignedCorrectly()
        {
            // Arrange & Act
            var user = new User 
            { 
                Login = "test_user", 
                FullName = "Іван Іваненко"
                // Role = UserRole.Viewer <-- Розкоментуй, якщо у тебе є Enum для ролей і ти його використовуєш
            };

            // Assert
            Assert.Equal("test_user", user.Login);
            Assert.Equal("Іван Іваненко", user.FullName);
        }

        [Fact]
        public void ActivityLog_Creation_SavesActionAndDescription()
        {
            // Arrange & Act
            var log = new ActivityLog 
            { 
                Action = "Створення", 
                Description = "Додано нове обладнання" 
            };

            // Assert
            Assert.Equal("Створення", log.Action);
            Assert.Contains("нове обладнання", log.Description);
        }

        // --- ТЕСТИ ДЛЯ КОНТЕКСТУ ДАНИХ (InventoryContext) ---

        [Fact]
        public void InventoryContext_Instance_IsNotNull()
        {
            // Act
            var context = InventoryContext.Instance;

            // Assert
            Assert.NotNull(context);
        }

        [Fact]
        public void InventoryContext_IsSingleton_ReturnsSameInstance()
        {
            // Act
            var context1 = InventoryContext.Instance;
            var context2 = InventoryContext.Instance;

            // Assert
            Assert.Same(context1, context2);
        }

        [Fact]
        public void InventoryContext_EquipmentsList_IsInitialized()
        {
            // Act
            var context = InventoryContext.Instance;

            // Assert
            Assert.NotNull(context.Equipments);
        }
    }
}