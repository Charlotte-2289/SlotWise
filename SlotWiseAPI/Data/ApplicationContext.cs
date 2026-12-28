using Microsoft.EntityFrameworkCore;
using SlotWiseAPI.Models;

namespace SlotWiseAPI.Data
{
    public class ApplicationContext : DbContext

    {
        public ApplicationContext(DbContextOptions options) : base(options)
        {
        }

        //Database tables
        public DbSet<UserItem> Users { get; set; }

        public DbSet<ResourceItem> Resources { get; set; }

        public DbSet<ResourceCategoryItem> ResourcesCategory { get; set; }

        public DbSet<ResourceAvailabilityItem> ResourcesAvailability { get; set; }

        public DbSet<ReservationItem> Reservations { get; set; }

        //Configure the database relationships and constraints

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure primary keys
            modelBuilder.Entity<UserItem>()
                .HasKey(u => u.UserID);

            modelBuilder.Entity<ResourceItem>()
                .HasKey(r => r.ResourceId);

            modelBuilder.Entity<ResourceCategoryItem>()
                .HasKey(c => c.CategoryId);

            modelBuilder.Entity<ResourceAvailabilityItem>()
                .HasKey(a => a.AvailabilityId);

            modelBuilder.Entity<ReservationItem>()
                .HasKey(r => r.ReservationId);
            //User->to Reservation (One to Many)
            modelBuilder.Entity<ReservationItem>()
                .HasOne(r => r.user)
                .WithMany(u => u.reservations)
                .HasForeignKey(r => r.UserId)
                //if anyone tries to delete the user gets stopped since there are still other reservations 
                .OnDelete(DeleteBehavior.Restrict);

            //Resource -> to Reservations (ONE TO MANY)
            modelBuilder.Entity<ReservationItem>()
                  .HasOne(r => r.resource)
                  .WithMany(resource=>resource.reservations)
                  .HasForeignKey(r => r.ResourceId)
                  .OnDelete(DeleteBehavior.Restrict);

            //A category can belong to many resources
            modelBuilder.Entity<ResourceItem>()
                .HasOne(r => r.Category)
                .WithMany(c => c.resources)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //Resource can have many availabilities
            modelBuilder.Entity<ResourceAvailabilityItem>()
                   .HasOne(r => r.Resource)
                   .WithMany(a => a.ResourceAvailability)
                   .HasForeignKey(r => r.ResourceId)
                   .OnDelete(DeleteBehavior.Cascade);

            //Unique category names
            modelBuilder.Entity<ResourceCategoryItem>()
                   .HasIndex(c => c.Name)
                   .IsUnique();

            //Onee availability record per resource per day
            modelBuilder.Entity<ResourceAvailabilityItem>()
                .HasIndex(a => new { a.ResourceId, a.Day_Of_Week })
                .IsUnique();
        } 

    }
}