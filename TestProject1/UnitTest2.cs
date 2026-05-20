using Xunit;
using EquipmentAccountingWeb.Models;
using EquipmentAccountingWeb.Data;
using System;

namespace EquipmentAccountingTests
{
    public class ModelTests 
    {
        [Fact]
        public void Equipment_Properties_AssignedCorrectly()
        {
            var equipment = new Projector
            { 
                Id = Guid.NewGuid(),
                Name = "Проектор Epson", 
                InventoryNumber = "PRJ-1024" 
            };

            Assert.Equal("Проектор Epson", equipment.Name);
            Assert.Equal("PRJ-1024", equipment.InventoryNumber);
        }

        [Fact]
        public void User_Properties_AssignedCorrectly()
        {
            var user = new User 
            { 
                Login = "test_user", 
                FullName = "Іван Іваненко"
            };

            Assert.Equal("test_user", user.Login);
            Assert.Equal("Іван Іваненко", user.FullName);
        }

        [Fact]
        public void ActivityLog_Creation_SavesActionAndDescription()
        {
            var log = new ActivityLog 
            { 
                Action = "Створення", 
                Description = "Додано нове обладнання" 
            };

            Assert.Equal("Створення", log.Action);
            Assert.Contains("нове обладнання", log.Description);
        }


        [Fact]
        public void InventoryContext_Instance_IsNotNull()
        {
            var context = InventoryContext.Instance;

            Assert.NotNull(context);
        }

        [Fact]
        public void InventoryContext_IsSingleton_ReturnsSameInstance()
        {
            var context1 = InventoryContext.Instance;
            var context2 = InventoryContext.Instance;

            Assert.Same(context1, context2);
        }

        [Fact]
        public void InventoryContext_EquipmentsList_IsInitialized()
        {
            var context = InventoryContext.Instance;

            Assert.NotNull(context.Equipments);
        }
    }
}