using LibraryAPI.Models;
using System.Collections.Generic;
using System;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}

		
		public DbSet<User> Users { get; set; }
		public DbSet<Book> Books { get; set; }
		public DbSet<Purchase> Purchases { get; set; }
		public DbSet<Subscription> Subscriptions { get; set; }
		public DbSet<ReadingActivity> ReadingActivities { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			
			modelBuilder.Entity<User>()
				.HasIndex(u => u.Email)
				.IsUnique();

			// Relationships: Purchase
			modelBuilder.Entity<Purchase>()
				.HasOne(p => p.User)
				.WithMany(u => u.Purchases)
				.HasForeignKey(p => p.UserId);

			modelBuilder.Entity<Purchase>()
				.HasOne(p => p.Book)
				.WithMany(b => b.Purchases)
				.HasForeignKey(p => p.BookId);

			// Subscription
			modelBuilder.Entity<Subscription>()
				.HasOne(s => s.User)
				.WithMany(u => u.Subscriptions)
				.HasForeignKey(s => s.UserId);

			// ReadingActivity
			modelBuilder.Entity<ReadingActivity>()
				.HasOne(r => r.User)
				.WithMany(u => u.ReadingActivities)
				.HasForeignKey(r => r.UserId);

			modelBuilder.Entity<ReadingActivity>()
				.HasOne(r => r.Book)
				.WithMany(b => b.ReadingActivities)
				.HasForeignKey(r => r.BookId);
		}
	}

}

