using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using ContactList.Controllers;
using ContactList.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContactList.Tests
{
    public class ContactListTests
    {
        private static ContactContext CreateSeededContext()
        {
            var options = new DbContextOptionsBuilder<ContactContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var ctx = new ContactContext(options);
            ctx.Database.EnsureCreated();
            return ctx;
        }

        [Fact]
        public void HomeController_Index_ReturnsContactsOrderedByFirstThenLastName()
        {
            using var ctx = CreateSeededContext();
            ctx.Contacts.Add(new Contact
            {
                ContactId = 10,
                FirstName = "Alice",
                LastName = "Adams",
                Phone = "111-222-333",
                Email = "alice.adams@example.com",
                CategoryId = 1
            });
            ctx.SaveChanges();

            var controller = new HomeController(ctx);
            var result = Assert.IsType<ViewResult>(controller.Index());
            var contacts = Assert.IsAssignableFrom<List<Contact>>(result.Model);

            Assert.Equal(4, contacts.Count);
            Assert.Equal("Adams", contacts[0].LastName);
            Assert.Equal("Ross", contacts[1].LastName);
            Assert.All(contacts, c => Assert.NotNull(c.Category));
        }

        [Fact]
        public void ContactController_Detail_LoadsCategoryAndReturnsNotFoundWhenMissing()
        {
            using var ctx = CreateSeededContext();
            var controller = new ContactController(ctx);

            var okResult = Assert.IsType<ViewResult>(controller.Detail(2, "alice-Ross"));
            var model = Assert.IsType<Contact>(okResult.Model);
            Assert.Equal("Alice", model.FirstName);
            Assert.NotNull(model.Category);
            Assert.Equal("Family", model.Category.Name);

            Assert.IsType<NotFoundResult>(controller.Detail(9999, "missing"));
        }

        [Fact]
        public void ContactController_Edit_CreatesAndUpdatesContact()
        {
            using var ctx = CreateSeededContext();
            var controller = new ContactController(ctx);

            var newContact = new Contact
            {
                FirstName = "Grace",
                LastName = "Hopper",
                Phone = "123-456-789",
                Email = "grace@example.com",
                CategoryId = 3
            };

            var createResult = Assert.IsType<RedirectToActionResult>(controller.Edit(newContact));
            Assert.Equal("Index", createResult.ActionName);
            Assert.Equal("Home", createResult.ControllerName);

            var saved = ctx.Contacts.Single(c => c.Email == "grace@example.com");
            saved.Phone = "987-654-321";

            var updateResult = Assert.IsType<RedirectToActionResult>(controller.Edit(saved));
            Assert.Equal("Index", updateResult.ActionName);
            Assert.Equal("987-654-321", ctx.Contacts.Find(saved.ContactId)!.Phone);
        }

        [Fact]
        public void ContactController_Edit_ReturnsViewWhenModelStateInvalid()
        {
            using var ctx = CreateSeededContext();
            var controller = new ContactController(ctx);
            controller.ModelState.AddModelError("Email", "Invalid email");

            var invalid = new Contact { FirstName = "Bad", LastName = "Input" };
            var result = Assert.IsType<ViewResult>(controller.Edit(invalid));

            Assert.Same(invalid, result.Model);
            Assert.Equal(3, ctx.Contacts.Count());
        }

        [Fact]
        public void ContactController_Delete_RemovesExistingAndReturnsNotFoundForUnknown()
        {
            using var ctx = CreateSeededContext();
            var controller = new ContactController(ctx);

            Assert.IsType<NotFoundResult>(controller.Delete(9999, "missing"));

            var deleteResult = Assert.IsType<RedirectToActionResult>(
                controller.Delete(new Contact { ContactId = 3 }));
            Assert.Equal("Index", deleteResult.ActionName);
            Assert.Null(ctx.Contacts.Find(3));

            Assert.IsType<NotFoundResult>(controller.Delete(new Contact { ContactId = 3 }));
        }

        [Fact]
        public void Contact_DataAnnotationsAndSlugWorkAsExpected()
        {
            var valid = new Contact
            {
                FirstName = "Mary Jane",
                LastName = "Watson",
                Phone = "123-456-789",
                Email = "mj@example.com",
                CategoryId = 1
            };
            Assert.Equal("mary-jane-Watson", valid.Slug);

            var validResults = new List<ValidationResult>();
            Assert.True(Validator.TryValidateObject(valid, new ValidationContext(valid), validResults, true));

            var invalid = new Contact
            {
                FirstName = "Test",
                LastName = "User",
                Phone = "12345",
                Email = "not-an-email",
                CategoryId = 0
            };
            var invalidResults = new List<ValidationResult>();
            Assert.False(Validator.TryValidateObject(invalid, new ValidationContext(invalid), invalidResults, true));
            Assert.Equal(3, invalidResults.Count);
        }
    }
}
