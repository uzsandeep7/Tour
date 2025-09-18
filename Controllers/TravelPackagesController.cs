using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TourismApp.Data;
using TourismApp.Models;
using Microsoft.AspNetCore.Identity;

namespace TourismApp.Controllers
{
    public class TravelPackagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public TravelPackagesController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: TravelPackages
        public async Task<IActionResult> Index()
        {
            var query = _context.TravelPackages.Include(t => t.Agency).AsQueryable();
            if (User.IsInRole("Admin"))
            {
                return View(await query.ToListAsync());
            }
            if (User.IsInRole("Agency"))
            {
                var uid = _userManager.GetUserId(User);
                query = query.Where(p => p.OwnerUserId == uid || p.Agency.OwnerUserId == uid);
                return View(await query.ToListAsync());
            }
            return View(await query.ToListAsync());
        }

        // GET: TravelPackages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = await _context.TravelPackages
                .Include(t => t.Agency)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelPackage == null)
            {
                return NotFound();
            }

            return View(travelPackage);
        }

        // GET: TravelPackages/Book/5
        [Authorize]
        public async Task<IActionResult> Book(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = await _context.TravelPackages
                .Include(t => t.Agency)
                .Include(t => t.TourDates)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelPackage == null)
            {
                return NotFound();
            }

            var booking = new Booking
            {
                TravelPackageId = travelPackage.Id
            };

            ViewData["TravelPackage"] = travelPackage;
            ViewData["TourDateId"] = new SelectList(travelPackage.TourDates, "Id", "StartDate");
            return View(booking);
        }

        // POST: TravelPackages/Book/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Book(int id, [Bind("TravelPackageId,TourDateId,Participants")] Booking booking)
        {
            if (id != booking.TravelPackageId)
            {
                return NotFound();
            }

            var travelPackage = await _context.TravelPackages
                .Include(t => t.TourDates)
                .FirstOrDefaultAsync(p => p.Id == booking.TravelPackageId);

            if (travelPackage == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                booking.TouristUserId = userId!;
                booking.Status = BookingStatus.Pending;
                booking.PaymentStatus = PaymentStatus.Pending;
                booking.CreatedAt = DateTime.UtcNow;

                // Capacity check
                var bookedCount = await _context.Bookings
                    .Where(b => b.TravelPackageId == booking.TravelPackageId)
                    .SumAsync(b => (int?)b.Participants) ?? 0;
                if (bookedCount + booking.Participants > travelPackage.GroupSizeLimit)
                {
                    ModelState.AddModelError(string.Empty, $"Not enough capacity for this booking. Only {travelPackage.GroupSizeLimit - bookedCount} spots remaining.");
                    ViewData["TravelPackage"] = travelPackage;
                    ViewData["TourDateId"] = new SelectList(travelPackage.TourDates, "Id", "StartDate", booking.TourDateId);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking created successfully! Your booking is pending confirmation.";
                return RedirectToAction(nameof(Details), new { id = booking.TravelPackageId });
            }

            ViewData["TravelPackage"] = travelPackage;
            ViewData["TourDateId"] = new SelectList(travelPackage.TourDates, "Id", "StartDate", booking.TourDateId);
            return View(booking);
        }

        // GET: TravelPackages/Create
        [Authorize(Roles = "Admin,Agency")]
        public IActionResult Create()
        {
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name");
            return View();
        }

        // POST: TravelPackages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,DurationDays,Price,GroupSizeLimit,ImageUrl,TravelAgencyId")] TravelPackage travelPackage)
        {
            if (ModelState.IsValid)
            {
                travelPackage.OwnerUserId = _userManager.GetUserId(User);
                _context.Add(travelPackage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name", travelPackage.TravelAgencyId);
            return View(travelPackage);
        }

        // GET: TravelPackages/Edit/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = await _context.TravelPackages.Include(p => p.Agency).FirstOrDefaultAsync(x => x.Id == id);
            if (travelPackage == null)
            {
                return NotFound();
            }
            if (!User.IsInRole("Admin") && travelPackage.OwnerUserId != _userManager.GetUserId(User) && travelPackage.Agency.OwnerUserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name", travelPackage.TravelAgencyId);
            return View(travelPackage);
        }

        // POST: TravelPackages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,DurationDays,Price,GroupSizeLimit,ImageUrl,TravelAgencyId")] TravelPackage travelPackage)
        {
            if (id != travelPackage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.TravelPackages.Include(p => p.Agency).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                    if (existing == null)
                    {
                        return NotFound();
                    }
                    if (!User.IsInRole("Admin") && existing.OwnerUserId != _userManager.GetUserId(User) && existing.Agency.OwnerUserId != _userManager.GetUserId(User))
                    {
                        return Forbid();
                    }
                    travelPackage.OwnerUserId = existing.OwnerUserId;
                    _context.Update(travelPackage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TravelPackageExists(travelPackage.Id))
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
            ViewData["TravelAgencyId"] = new SelectList(_context.TravelAgencies, "Id", "Name", travelPackage.TravelAgencyId);
            return View(travelPackage);
        }

        // GET: TravelPackages/Delete/5
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = await _context.TravelPackages
                .Include(t => t.Agency)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (travelPackage == null)
            {
                return NotFound();
            }
            if (!User.IsInRole("Admin") && travelPackage.OwnerUserId != _userManager.GetUserId(User) && travelPackage.Agency.OwnerUserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(travelPackage);
        }

        // POST: TravelPackages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Agency")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var travelPackage = await _context.TravelPackages.Include(p => p.Agency).FirstOrDefaultAsync(p => p.Id == id);
            if (travelPackage != null)
            {
                if (!User.IsInRole("Admin") && travelPackage.OwnerUserId != _userManager.GetUserId(User) && travelPackage.Agency.OwnerUserId != _userManager.GetUserId(User))
                {
                    return Forbid();
                }
                _context.TravelPackages.Remove(travelPackage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TravelPackageExists(int id)
        {
            return _context.TravelPackages.Any(e => e.Id == id);
        }
    }
}
