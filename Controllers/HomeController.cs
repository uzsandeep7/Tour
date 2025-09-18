using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TourismApp.Models;
using Microsoft.EntityFrameworkCore;
using TourismApp.Data;

namespace TourismApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _db;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index()
    {
        var vm = new HomeViewModel
        {
            FeaturedPackages = _db.TravelPackages.Include(p => p.Agency).OrderByDescending(p => p.Id).Take(5).ToList(),
            UpcomingTourDates = _db.TourDates.Include(d => d.Package).OrderBy(d => d.StartDate).Take(5).ToList()
        };
        return View(vm);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
