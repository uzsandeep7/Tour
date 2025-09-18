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
    public class TourGuidesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public TourGuidesController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TourGuides
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return View(await _context.TourGuides.Include(t => t.Agency).ToListAsync());
            }
            else if (User.IsInRole("Agency"))
            {
                var uid = _userManager.GetUserId(User);
                return View(await _context.TourGuides.Include(t => t.Agency).Where(g => g.Agency.OwnerUserId == uid).ToListAsync());
            }
            else
            {
                // Tourists can view all tour guides
                return View(await _context.TourGuides.Include(t => t.Agency).ToListAsync());
            }
        }

        // GET: TourGuides/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourGuide = await _context.TourGuides
                .Include(t => t.Agency)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tourGuide == null)
            {
                return NotFound();
            }

            return View(tourGuide);
        }

        // GET: TourGuides/Create
        [Authorize(Roles = "Admin,Agency")]
        public IActionResult Create()
        {
            var uid = _userManager.GetUserId(User);
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies.Where(a => a.OwnerUserId == uid), "Id", "Name");
            return View();
        }

        // POST: TourGuides/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Create([Bind("Id,FullName,Bio,PhotoUrl,TravelAgencyId")] TourGuide tourGuide)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tourGuide);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var uid2 = _userManager.GetUserId(User);
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies.Where(a => a.OwnerUserId == uid2), "Id", "Name", tourGuide.TravelAgencyId);
            return View(tourGuide);
        }

        // GET: TourGuides/Edit/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourGuide = await _context.TourGuides.FindAsync(id);
            if (tourGuide == null)
            {
                return NotFound();
            }
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name", tourGuide.TravelAgencyId);
            return View(tourGuide);
        }

        // POST: TourGuides/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Bio,PhotoUrl,TravelAgencyId")] TourGuide tourGuide)
        {
            if (id != tourGuide.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tourGuide);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TourGuideExists(tourGuide.Id))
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
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name", tourGuide.TravelAgencyId);
            return View(tourGuide);
        }

        // GET: TourGuides/Delete/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tourGuide = await _context.TourGuides
                .Include(t => t.Agency)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tourGuide == null)
            {
                return NotFound();
            }

            return View(tourGuide);
        }

        // POST: TourGuides/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tourGuide = await _context.TourGuides.FindAsync(id);
            if (tourGuide != null)
            {
                _context.TourGuides.Remove(tourGuide);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TourGuideExists(int id)
        {
            return _context.TourGuides.Any(e => e.Id == id);
        }
    }
}
