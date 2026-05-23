using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers
{
    public class CertificationsController : Controller
    {
        private readonly ApplicationContext _context;

        public CertificationsController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: Certifications
        public async Task<IActionResult> Index()
        {
            return View(await _context.Certificates.ToListAsync());
        }

        // GET: Certifications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var certification = await _context.Certificates
                .FirstOrDefaultAsync(c => c.Id == id);

            if (certification == null)
                return RedirectToAction("Portfolio", "Home");

            return View(certification);
        }

        // GET: Certifications/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Certifications/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Issuer,Description,Year,Link")] Certification certification)
        {
            if (ModelState.IsValid)
            {
                _context.Add(certification);
                await _context.SaveChangesAsync();
                return RedirectToAction("Portfolio", "Home");
            }
            return View(certification);
        }

        // GET: Certifications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var certification = await _context.Certificates.FindAsync(id);

            if (certification == null)
                return RedirectToAction("Portfolio", "Home");

            return View(certification);
        }

        // POST: Certifications/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Issuer,Description,Year,Link")] Certification certification)
        {
            if (id != certification.Id)
                return RedirectToAction("Portfolio", "Home");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(certification);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Certificates.Any(c => c.Id == certification.Id))
                        return RedirectToAction("Portfolio", "Home");
                    else
                        throw;
                }

                return RedirectToAction("Portfolio", "Home");
            }

            return View(certification);
        }

        // GET: Certifications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Portfolio", "Home");

            var certification = await _context.Certificates
                .FirstOrDefaultAsync(c => c.Id == id);

            if (certification == null)
                return RedirectToAction("Portfolio", "Home");

            return View(certification);
        }

        // POST: Certifications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var certification = await _context.Certificates.FindAsync(id);
            if (certification != null)
            {
                _context.Certificates.Remove(certification);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Portfolio", "Home");
        }
    }
}