using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismApp.Data;

namespace TourismApp.Controllers;

[Authorize(Roles = "Admin,Agency")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> BookingActivity()
    {
        var data = await _context.Bookings
            .Include(b => b.Package)
            .GroupBy(b => b.Package.Title)
            .Select(g => new BookingReportItem { PackageTitle = g.Key, TotalParticipants = g.Sum(x => x.Participants) })
            .OrderByDescending(x => x.TotalParticipants)
            .ToListAsync();
        return View(data);
    }

    public class BookingReportItem
    {
        public string PackageTitle { get; set; } = string.Empty;
        public int TotalParticipants { get; set; }
    }
}


