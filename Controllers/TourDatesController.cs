using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TourismApp.Data;
using TourismApp.Models;

namespace TourismApp.Controllers
{
    public class TourDatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public TourDatesController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TourDates
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return View(await _context.TourDates.Include(t => t.Package).ToListAsync());
            }
            else if (User.IsInRole("Agency"))
            {
                var uid = _userManager.GetUserId(User);
                return View(await _context.TourDates.Include(t => t.Package).Where(d => d.Package.OwnerUserId == uid || d.Package.Agency.OwnerUserId == uid).ToListAsync());
            }
            else
            {
                // Tourists can view all tour dates
                return View(await _context.TourDates.Include(t => t.Package).ToListAsync());
            }
        }

        // GET: TourDates/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourDate = await _context.TourDates
                .Include(t => t.Package)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tourDate == null)
            {
                return NotFound();
            }

            return View(tourDate);
        }

        // GET: TourDates/Create
        [Authorize(Roles = "Admin,Agency")]
        public IActionResult Create()
        {
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title");
            return View();
        }

        // POST: TourDates/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Create([Bind("Id,StartDate,EndDate,TravelPackageId")] TourDate tourDate)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tourDate);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", tourDate.TravelPackageId);
            return View(tourDate);
        }

        // GET: TourDates/Edit/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourDate = await _context.TourDates.FindAsync(id);
            if (tourDate == null)
            {
                return NotFound();
            }
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", tourDate.TravelPackageId);
            return View(tourDate);
        }

        // POST: TourDates/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartDate,EndDate,TravelPackageId")] TourDate tourDate)
        {
            if (id != tourDate.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tourDate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TourDateExists(tourDate.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", tourDate.TravelPackageId);
            return View(tourDate);
        }

        // GET: TourDates/Delete/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourDate = await _context.TourDates
                .Include(t => t.Package)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tourDate == null)
            {
                return NotFound();
            }

            return View(tourDate);
        }

        // POST: TourDates/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tourDate = await _context.TourDates.FindAsync(id);
            if (tourDate != null)
            {
                _context.TourDates.Remove(tourDate);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TourDateExists(int id)
        {
            return _context.TourDates.Any(e => e.Id == id);
        }
    }
}
