using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;
using Portfolio.ViewModels;
using Portfolio.Data; // make sure this matches your DbContext namespace
using System.Diagnostics;
using System.Linq;

namespace Portfolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;

        // ✅ Inject DbContext
        public HomeController(ApplicationContext context)
        {
            _context = context;
        }

        // ✅ KEEP ONLY ONE Index method

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Projects()
        {
            return View();
        }

        public IActionResult Certifications()
        {
            return View();
        }

        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Portfolio()
        {
            var viewModel = new PortfolioViewModel
            {
                // Sort Achievements by Year descending (newest first)
                Achievements = _context.Achievements
            .OrderByDescending(a => a.Achievement_Year)
            .ToList(),

                // Sort Certifications by Year descending (newest first)
                Certifications = _context.Certificates
            .OrderByDescending(c => c.Year)
            .ToList()
            };

            return View(viewModel); // /Views/Home/Portfolio.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}