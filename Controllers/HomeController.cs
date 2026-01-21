using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewEventApp.DAL.Contexts;
using NewEventApp.Models;

namespace NewEventApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Speaker> speakers = await _context.Speakers.ToListAsync();
            return View(speakers);
        }

        

    }
}
