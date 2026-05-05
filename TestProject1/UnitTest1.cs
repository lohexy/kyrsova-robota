using Xunit;
using Moq;
using EquipmentAccountingWeb.Controllers;
using EquipmentAccountingWeb.Models;
using EquipmentAccountingWeb.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace EquipmentAccountingTests
{
    public class MaintenanceControllerTests
    {
        private readonly MaintenanceController _controller;
        private readonly InventoryContext _context;

        public MaintenanceControllerTests()
        {
            _context = InventoryContext.Instance; 
            _controller = new MaintenanceController(_context);
        }

        [Fact]
        public void Index_ReturnsViewResult_WithListOfEquipment()
        {
            var result = _controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(viewResult.Model);
        }

        [Fact]
        public void Complete_Get_ReturnsNotFound_WhenIdIsInvalid()
        {
            var result = _controller.Complete(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Complete_Get_ReturnsView_WhenEquipmentExists()
        {
            var id = Guid.NewGuid();
            _context.Equipments.Add(new Equipment { Id = id, Name = "Test" });

            var result = _controller.Complete(id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Equipment>(viewResult.Model);
            Assert.Equal(id, model.Id);
        }

        [Fact]
        public void Complete_Post_UpdatesStatusToActive()
        {
            var id = Guid.NewGuid();
            var equipment = new Equipment { Id = id, Status = EquipmentStatus.InRepair };
            _context.Equipments.Add(equipment);

            var model = new Equipment { Id = id, Status = EquipmentStatus.Active, RepairNotes = "Fixed" };

            _controller.Complete(model);

            var updated = _context.Equipments.First(e => e.Id == id);
            Assert.Equal(EquipmentStatus.Active, updated.Status);
        }

        [Fact]
        public void Complete_Post_ClearsMaintenanceDate_WhenActive()
        {
            var id = Guid.NewGuid();
            _context.Equipments.Add(new Equipment { Id = id, NextMaintenanceDate = DateTime.Now });
            var model = new Equipment { Id = id, Status = EquipmentStatus.Active };

            _controller.Complete(model);

            var updated = _context.Equipments.First(e => e.Id == id);
            Assert.Null(updated.NextMaintenanceDate);
        }

        [Fact]
        public void Complete_Post_RedirectsToIndex()
        {
            var id = Guid.NewGuid();
            _context.Equipments.Add(new Equipment { Id = id });
            var model = new Equipment { Id = id, Status = EquipmentStatus.Active };

            var result = _controller.Complete(model);

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public void Controller_HasAuthorizeAttribute()
        {
            var type = typeof(MaintenanceController);
            var attributes = type.GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute), true);
            Assert.True(attributes.Any());
        }

        [Fact]
        public void Complete_Post_ReturnsNotFound_IfEquipmentMissingInDb()
        {
            var result = _controller.Complete(new Equipment { Id = Guid.NewGuid() });

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Complete_Post_SavesRepairNotes()
        {
            var id = Guid.NewGuid();
            _context.Equipments.Add(new Equipment { Id = id });
            string note = "Checked everything";

            _controller.Complete(new Equipment { Id = id, Status = EquipmentStatus.Active, RepairNotes = note });

            Assert.Equal(note, _context.Equipments.First(e => e.Id == id).RepairNotes);
        }

        [Fact]
        public void Index_FiltersOutActiveEquipmentWithoutDate()
        {
            _context.Equipments.Clear();
            _context.Equipments.Add(new Equipment { Status = EquipmentStatus.Active, NextMaintenanceDate = null });
            _context.Equipments.Add(new Equipment { Status = EquipmentStatus.InRepair });

            var result = _controller.Index() as ViewResult;
            var model = result.Model as System.Collections.Generic.List<Equipment>;

            Assert.Single(model);
        }
    }
}