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
    [Authorize(Roles = "Admin,Agency")]
    public class TravelAgenciesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public TravelAgenciesController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TravelAgencies
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return View(await _context.TravelAgencies.ToListAsync());
            }
            var uid = _userManager.GetUserId(User);
            return View(await _context.TravelAgencies.Where(a => a.OwnerUserId == uid).ToListAsync());
        }

        // GET: TravelAgencies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelAgency = await _context.TravelAgencies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelAgency == null)
            {
                return NotFound();
            }

            return View(travelAgency);
        }

        // GET: TravelAgencies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TravelAgencies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,LogoUrl,ContactName,ContactEmail,ContactPhone")] TravelAgency travelAgency)
        {
            if (ModelState.IsValid)
            {
                travelAgency.OwnerUserId = _userManager.GetUserId(User);
                _context.Add(travelAgency);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(travelAgency);
        }

        // GET: TravelAgencies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelAgency = await _context.TravelAgencies.FindAsync(id);
            if (travelAgency == null)
            {
                return NotFound();
            }
            if (!User.IsInRole("Admin") && travelAgency.OwnerUserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }
            return View(travelAgency);
        }

        // POST: TravelAgencies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,LogoUrl,ContactName,ContactEmail,ContactPhone")] TravelAgency travelAgency)
        {
            if (id != travelAgency.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.TravelAgencies.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
                    if (existing == null)
                    {
                        return NotFound();
                    }
                    if (!User.IsInRole("Admin") && existing.OwnerUserId != _userManager.GetUserId(User))
                    {
                        return Forbid();
                    }
                    travelAgency.OwnerUserId = existing.OwnerUserId;
                    _context.Update(travelAgency);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TravelAgencyExists(travelAgency.Id))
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
            return View(travelAgency);
        }

        // GET: TravelAgencies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelAgency = await _context.TravelAgencies
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelAgency == null)
            {
                return NotFound();
            }
            if (!User.IsInRole("Admin") && travelAgency.OwnerUserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(travelAgency);
        }

        // POST: TravelAgencies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var travelAgency = await _context.TravelAgencies.FindAsync(id);
            if (travelAgency != null)
            {
                if (!User.IsInRole("Admin") && travelAgency.OwnerUserId != _userManager.GetUserId(User))
                {
                    return Forbid();
                }
                _context.TravelAgencies.Remove(travelAgency);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TravelAgencyExists(int id)
        {
            return _context.TravelAgencies.Any(e => e.Id == id);
        }
    }
}
