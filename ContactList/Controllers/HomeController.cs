using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContactList.Models;

namespace ContactList.Controllers
{
    public class HomeController : Controller
    {
        private readonly ContactContext context;

        public HomeController(ContactContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var contacts = context.Contacts
                .Include(m => m.Category)
                .OrderBy(m => m.FirstName)
                .ThenBy(m => m.LastName)
                .ToList();
            return View(contacts);
        }
    }
}
