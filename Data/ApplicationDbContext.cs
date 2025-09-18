using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrailNepal.Models;

namespace TrailNepal.Data
{
    public class TrailNepalDbContext : IdentityDbContext<ApplicationUser>
    {
        public TrailNepalDbContext(DbContextOptions<TrailNepalDbContext> options)
            : base(options)
        {
        }

        // DbSets for your models
        public DbSet<TravelAgency> TravelAgencies => Set<TravelAgency>();
        public DbSet<TourGuide> TourGuides => Set<TourGuide>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<TourDate> TourDates => Set<TourDate>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Many-to-many: Package <-> TourGuide
            builder.Entity<Package>()
                .HasMany(p => p.TourGuides)
                .WithMany(tg => tg.Packages);
        }
    }
}
