using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TourismApp.Models;

namespace TourismApp.Data;

public static class IdentitySeed
{
    public const string RoleAdmin = "Admin";
    public const string RoleAgency = "Agency";
    public const string RoleTourGuide = "TourGuide";
    public const string RoleTourist = "Tourist";

    public static async Task EnsureSeededAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        foreach (var role in new[] { RoleAdmin, RoleAgency, RoleTourGuide, RoleTourist })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = "admin@tourism.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, FullName = "Administrator" };
            await userManager.CreateAsync(admin, "Admin!12345");
            await userManager.AddToRoleAsync(admin, RoleAdmin);
        }

        // Seed a sample agency user
        var agencyEmail = "agency@tourism.local";
        var agencyUser = await userManager.FindByEmailAsync(agencyEmail);
        if (agencyUser is null)
        {
            agencyUser = new ApplicationUser { UserName = agencyEmail, Email = agencyEmail, EmailConfirmed = true, FullName = "Sample Agency" };
            await userManager.CreateAsync(agencyUser, "Agency!12345");
            await userManager.AddToRoleAsync(agencyUser, RoleAgency);
        }

        // Seed tourist user
        var touristEmail = "tourist@tourism.local";
        var touristUser = await userManager.FindByEmailAsync(touristEmail);
        if (touristUser is null)
        {
            touristUser = new ApplicationUser { UserName = touristEmail, Email = touristEmail, EmailConfirmed = true, FullName = "Sample Tourist" };
            await userManager.CreateAsync(touristUser, "Tourist!12345");
            await userManager.AddToRoleAsync(touristUser, RoleTourist);
        }

        // Seed domain data if empty
        if (!await db.TravelAgencies.AnyAsync())
        {
            var agency = new TravelAgency
            {
                Name = "ExploreX Travel",
                Description = "Adventure and cultural tours",
                ContactName = "Alex Smith",
                ContactEmail = "contact@explorex.local",
                ContactPhone = "+61 400 000 000",
                OwnerUserId = agencyUser.Id
            };
            db.TravelAgencies.Add(agency);
            await db.SaveChangesAsync();

            var guide1 = new TourGuide { FullName = "John Doe", Bio = "Experienced city guide", TravelAgencyId = agency.Id };
            var guide2 = new TourGuide { FullName = "Jane Lee", Bio = "Nature and hiking expert", TravelAgencyId = agency.Id };
            db.TourGuides.AddRange(guide1, guide2);
            await db.SaveChangesAsync();

            var pkg1 = new TravelPackage
            {
                Title = "Sydney Highlights",
                Description = "Opera House, Harbour Bridge, and The Rocks",
                DurationDays = 2,
                Price = 299,
                GroupSizeLimit = 20,
                TravelAgencyId = agency.Id,
                OwnerUserId = agencyUser.Id
            };
            var pkg2 = new TravelPackage
            {
                Title = "Blue Mountains Hike",
                Description = "Full-day hiking adventure",
                DurationDays = 1,
                Price = 199,
                GroupSizeLimit = 15,
                TravelAgencyId = agency.Id,
                OwnerUserId = agencyUser.Id
            };
            db.TravelPackages.AddRange(pkg1, pkg2);
            await db.SaveChangesAsync();

            // Link guides
            pkg1.TourGuides.Add(guide1);
            pkg2.TourGuides.Add(guide2);
            await db.SaveChangesAsync();

            // Add dates
            var td1 = new TourDate { TravelPackageId = pkg1.Id, StartDate = DateTime.Today.AddDays(7), EndDate = DateTime.Today.AddDays(9) };
            var td2 = new TourDate { TravelPackageId = pkg2.Id, StartDate = DateTime.Today.AddDays(14), EndDate = DateTime.Today.AddDays(14) };
            db.TourDates.AddRange(td1, td2);
            await db.SaveChangesAsync();

            // Sample booking and feedback
            var booking = new Booking
            {
                TouristUserId = touristUser.Id,
                TravelPackageId = pkg1.Id,
                TourDateId = td1.Id,
                Participants = 2,
                Status = BookingStatus.Confirmed,
                PaymentStatus = PaymentStatus.Paid,
                CreatedAt = DateTime.UtcNow
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            db.Feedbacks.Add(new Feedback { BookingId = booking.Id, Rating = 5, Comments = "Amazing tour!", CreatedAt = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }
    }
}


