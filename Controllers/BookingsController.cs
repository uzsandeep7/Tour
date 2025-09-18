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
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var applicationDbContext = _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.TourDate)
                .Where(b => User.IsInRole("Admin") || User.IsInRole("Agency") ? true : b.TouristUserId == userId);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.TourDate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title");
            ViewData["TourDateId"] = new SelectList(_context.TourDates, "Id", "StartDate");
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TravelPackageId,TourDateId,Participants")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                var userId = _userManager.GetUserId(User);
                booking.TouristUserId = userId!;
                booking.Status = BookingStatus.Pending;
                booking.PaymentStatus = PaymentStatus.Pending;
                booking.CreatedAt = DateTime.UtcNow;

                // capacity check
                var package = await _context.TravelPackages.Include(p => p.Bookings).FirstOrDefaultAsync(p => p.Id == booking.TravelPackageId);
                if (package == null)
                {
                    return NotFound();
                }
                var bookedCount = await _context.Bookings
                    .Where(b => b.TravelPackageId == booking.TravelPackageId)
                    .SumAsync(b => (int?)b.Participants) ?? 0;
                if (bookedCount + booking.Participants > package.GroupSizeLimit)
                {
                    ModelState.AddModelError(string.Empty, "Not enough capacity for this booking.");
                    ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", booking.TravelPackageId);
                    ViewData["TourDateId"] = new SelectList(_context.TourDates, "Id", "StartDate", booking.TourDateId);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", booking.TravelPackageId);
            ViewData["TourDateId"] = new SelectList(_context.TourDates, "Id", "StartDate", booking.TourDateId);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", booking.TravelPackageId);
            ViewData["TourDateId"] = new SelectList(_context.TourDates, "Id", "StartDate", booking.TourDateId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TouristUserId,TravelPackageId,TourDateId,Participants,Status,PaymentStatus,CreatedAt")] Booking booking)
        {
            if (id != booking.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.Id))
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
            ViewData["TravelPackageId"] = new SelectList(_context.TravelPackages, "Id", "Title", booking.TravelPackageId);
            ViewData["TourDateId"] = new SelectList(_context.TourDates, "Id", "StartDate", booking.TourDateId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Package)
                .Include(b => b.TourDate)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.Id == id);
        }
    }
}
