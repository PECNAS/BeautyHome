
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace WebApplication1.Models
{
	public class AppDbContext : DbContext
	{
		public DbSet<Client> Clients { get; set; }
		public DbSet<Booking> Bookings { get; set; }
		public DbSet<Master> Masters { get; set; }
		public DbSet<MasterService> MasterServices { get; set; }
		public DbSet<ServiceType> ServiceTypes { get; set; }
		public DbSet<Review> Reviews { get; set; }

		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
			Database.EnsureCreated();
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Client
			modelBuilder.Entity<Client>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasIndex(e => e.Login).IsUnique();
				entity.HasIndex(e => e.Phone).IsUnique();
			});

			// ServiceType
			modelBuilder.Entity<ServiceType>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasIndex(e => e.Name).IsUnique();
			});

			// Master
			modelBuilder.Entity<Master>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasIndex(e => e.Login).IsUnique();
				entity.HasIndex(e => e.Phone).IsUnique();
			});

			// MasterService
			modelBuilder.Entity<MasterService>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasOne(e => e.Master)
					  .WithMany()
					  .HasForeignKey(e => e.MasterId)
					  .OnDelete(DeleteBehavior.Cascade);
				entity.HasOne(e => e.ServiceType)
					  .WithMany()
					  .HasForeignKey(e => e.ServiceTypeId)
					  .OnDelete(DeleteBehavior.Restrict);
			});

			// Booking
			modelBuilder.Entity<Booking>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasOne(e => e.Client)
					  .WithMany()
					  .HasForeignKey(e => e.ClientId)
					  .OnDelete(DeleteBehavior.Cascade);
				entity.HasOne(e => e.MasterService)
					  .WithMany()
					  .HasForeignKey(e => e.MasterServiceId)
					  .OnDelete(DeleteBehavior.Restrict);
				entity.Property(e => e.Status)
					  .HasConversion<string>()
					  .HasMaxLength(20);
				entity.HasCheckConstraint("CK_Booking_Status",
					$"\"{nameof(Booking.Status)}\" IN ('pending', 'confirmed', 'completed', 'cancelled')");
			});

			// Review
			modelBuilder.Entity<Review>(entity =>
			{
				entity.HasKey(e => e.Id);
				entity.HasOne(e => e.Client)
					  .WithMany()
					  .HasForeignKey(e => e.ClientId)
					  .OnDelete(DeleteBehavior.Cascade);
				entity.HasOne(e => e.Master)
					  .WithMany()
					  .HasForeignKey(e => e.MasterId)
					  .OnDelete(DeleteBehavior.Cascade);
				entity.HasOne(e => e.MasterService)
					  .WithMany()
					  .HasForeignKey(e => e.MasterServiceId)
					  .OnDelete(DeleteBehavior.Restrict);
				entity.Property(e => e.Rating).IsRequired();
				entity.HasCheckConstraint("CK_Review_Rating", "\"Rating\" BETWEEN 1 AND 5");
			});
		}

	}
}
