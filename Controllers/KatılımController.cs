using Microsoft.AspNetCore.Mvc;
using etkinlikuygulaması.Data;
using etkinlikuygulaması.Models;


namespace etkinlikuygulaması.Controllers
{
    public class KatılımController : Controller
    {
        private readonly AppDbContext _context;

        public KatılımController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Katılım model)
        {
            if (ModelState.IsValid)
            {
                _context.Katılımlar.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index");
        }
    }
}