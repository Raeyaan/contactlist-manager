using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContactList.Models;

namespace ContactList.Controllers
{
    public class ContactController : Controller
    {
        private readonly ContactContext context;

        public ContactController(ContactContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Categories = context.Categories.OrderBy(g => g.Name).ToList();
            ViewBag.Referrer = "Add";
            return View("Edit", new Contact());
        }

        [HttpGet]
        public IActionResult Edit(int id, string? slug = null)
        {
            var contact = context.Contacts.Find(id);
            if (contact == null)
            {
                return NotFound();
            }

            ViewBag.Action = "Edit";
            ViewBag.Categories = context.Categories.OrderBy(g => g.Name).ToList();
            return View(contact);
        }

        [HttpGet]
        public IActionResult Detail(int id, string? slug = null)
        {
            var contact = context.Contacts
                .Include(c => c.Category)
                .FirstOrDefault(c => c.ContactId == id);
            if (contact == null)
            {
                return NotFound();
            }

            ViewBag.Action = "Detail";
            ViewBag.Categories = context.Categories.OrderBy(g => g.Name).ToList();
            return View(contact);
        }

        [HttpPost]
        public IActionResult Edit(Contact contact)
        {
            if (ModelState.IsValid)
            {
                if (contact.ContactId == 0)
                    context.Contacts.Add(contact);
                else
                    context.Contacts.Update(contact);

                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Action = (contact.ContactId == 0) ? "Add" : "Edit";
            ViewBag.Categories = context.Categories.OrderBy(g => g.Name).ToList();
            return View(contact);
        }

        [HttpGet]
        public IActionResult Delete(int id, string? slug = null)
        {
            var contact = context.Contacts.Find(id);
            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        [HttpPost]
        public IActionResult Delete(Contact contact)
        {
            var existing = context.Contacts.Find(contact.ContactId);
            if (existing == null)
            {
                return NotFound();
            }

            context.Contacts.Remove(existing);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}
