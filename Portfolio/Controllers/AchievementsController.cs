using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class AchievementsController : Controller
    {
        private readonly ApplicationContext _context;

        public AchievementsController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: Achievements
        public async Task<IActionResult> Index()
        {
            return View(await _context.Achievements.ToListAsync());
        }

        // GET: Achievements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var achievement = await _context.Achievements
                .FirstOrDefaultAsync(m => m.Id == id);

            if (achievement == null)
                return RedirectToAction("Portfolio", "Home");

            return View(achievement);
        }

        // GET: Achievements/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Achievements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Achievement_Name,Achievement_IsCompleted,Achievement_Institute,Achievement_Year")] Achievement achievement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(achievement);
                await _context.SaveChangesAsync();
                return RedirectToAction("Portfolio", "Home");
            }

            return View(achievement);
        }

        // GET: Achievements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var achievement = await _context.Achievements.FindAsync(id);

            if (achievement == null)
                return RedirectToAction("Portfolio", "Home");

            return View(achievement);
        }

        // POST: Achievements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Achievement_Name,Achievement_IsCompleted,Achievement_Institute,Achievement_Year")] Achievement achievement)
        {
            if (id != achievement.Id)
                return RedirectToAction("Portfolio", "Home");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(achievement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Achievements.Any(e => e.Id == achievement.Id))
                        return RedirectToAction("Portfolio", "Home");
                    else
                        throw;
                }

                return RedirectToAction("Portfolio", "Home");
            }

            return View(achievement);
        }

        // GET: Achievements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var achievement = await _context.Achievements
                .FirstOrDefaultAsync(m => m.Id == id);

            if (achievement == null)
                return RedirectToAction("Portfolio", "Home");

            return View(achievement);
        }

        // POST: Achievements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var achievement = await _context.Achievements.FindAsync(id);

            if (achievement != null)
            {
                _context.Achievements.Remove(achievement);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Portfolio", "Home");
        }
    }
}