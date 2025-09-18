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
    public class FeedbacksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<TourismApp.Models.ApplicationUser> _userManager;

        public FeedbacksController(ApplicationDbContext context, UserManager<TourismApp.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Feedbacks
        public async Task<IActionResult> Index()
        {
            IQueryable<Feedback> query = _context.Feedbacks.Include(f => f.Booking);
            if (User.IsInRole("Admin") || User.IsInRole("Agency"))
            {
                return View(await query.ToListAsync());
            }
            var uid = _userManager.GetUserId(User);
            query = query.Where(f => f.Booking.TouristUserId == uid);
            return View(await query.ToListAsync());
        }

        // GET: Feedbacks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedbacks
                .Include(f => f.Booking)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // GET: Feedbacks/Create
        public IActionResult Create()
        {
            var uid = _userManager.GetUserId(User);
            var myCompleted = _context.Bookings
                .Where(b => b.TouristUserId == uid)
                .Select(b => new { b.Id, Label = "#" + b.Id + " - " + b.CreatedAt.ToShortDateString() })
                .ToList();
            ViewData["BookingId"] = new SelectList(myCompleted, "Id", "Label");
            return View();
        }

        // POST: Feedbacks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Rating,Comments,BookingId")] Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                var uid = _userManager.GetUserId(User);
                var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == feedback.BookingId);
                if (booking == null || booking.TouristUserId != uid)
                {
                    return Forbid();
                }
                feedback.CreatedAt = DateTime.UtcNow;
                _context.Add(feedback);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var myCompleted = _context.Bookings
                .Where(b => b.TouristUserId == _userManager.GetUserId(User))
                .Select(b => new { b.Id, Label = "#" + b.Id + " - " + b.CreatedAt.ToShortDateString() })
                .ToList();
            ViewData["BookingId"] = new SelectList(myCompleted, "Id", "Label", feedback.BookingId);
            return View(feedback);
        }

        // GET: Feedbacks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
            {
                return NotFound();
            }
            ViewData["BookingId"] = new SelectList(_context.Bookings, "Id", "TouristUserId", feedback.BookingId);
            return View(feedback);
        }

        // POST: Feedbacks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Rating,Comments,BookingId,CreatedAt")] Feedback feedback)
        {
            if (id != feedback.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(feedback);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeedbackExists(feedback.Id))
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
            ViewData["BookingId"] = new SelectList(_context.Bookings, "Id", "TouristUserId", feedback.BookingId);
            return View(feedback);
        }

        // GET: Feedbacks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var feedback = await _context.Feedbacks
                .Include(f => f.Booking)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (feedback == null)
            {
                return NotFound();
            }

            return View(feedback);
        }

        // POST: Feedbacks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback != null)
            {
                _context.Feedbacks.Remove(feedback);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FeedbackExists(int id)
        {
            return _context.Feedbacks.Any(e => e.Id == id);
        }
    }
}
