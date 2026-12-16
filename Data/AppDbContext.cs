using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BarberApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BarberApi.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<BarberShop> BarberShops => Set<BarberShop>();
        public DbSet<Barber> Barbers  => Set<Barber>();
        public DbSet<Cut> Cuts => Set<Cut>();
        public DbSet<WorksHour> WorksHours => Set<WorksHour>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<Comment> Comments => Set<Comment>();

        public DbSet<Reservation> Reservations => Set<Reservation>();

        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        public DbSet<Plan> Plans => Set<Plan>();

        public DbSet<Branches> Branches => Set<Branches>();

        public DbSet<Governments> Governments => Set<Governments>();




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Barber>()
                .HasOne(b => b.User)
                .WithMany(u => u.Barbers)
                .HasForeignKey(b => b.userId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Branch)
                .WithMany(bs => bs.Comments)
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Barber>()
                .HasOne(b => b.Branch)
                .WithMany(bs => bs.Barbers)
                .HasForeignKey(b => b.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cut>()
                .HasOne(c => c.Branch)
                .WithMany(bs => bs.Cuts)
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorksHour>()
                .HasOne(wh => wh.Branch)
                .WithMany(bs => bs.WorksHours)
                .HasForeignKey(wh => wh.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.BarberShop)
                .WithMany(bs => bs.Subscriptions)
                .HasForeignKey(s => s.BarberShopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.Plan)
                .WithMany(p => p.Subscriptions)
                .HasForeignKey(s => s.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Barber)
                .WithMany(b => b.Reservations)
                .HasForeignKey(r => r.BarberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Cut)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.CutId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Branch)
                .WithMany(bs => bs.Reservations)
                .HasForeignKey(r => r.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorksHour>()
                .HasOne(wh => wh.Branch)
                .WithMany(bs => bs.WorksHours)
                .HasForeignKey(wh => wh.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Governments>()
                .HasOne(g => g.Admin)
                .WithMany(u => u.Governments)
                .HasForeignKey(g => g.AdminId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Governments>()
                .HasOne(g => g.Branch)
                .WithMany(bs => bs.Governments)
                .HasForeignKey(g => g.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            

            modelBuilder.Entity<RefreshToken>(e =>
                {
                    e.HasIndex(t => t.TokenHash).IsUnique();
                    e.HasIndex(t => t.UserId);
                    e.Property(t => t.TokenHash).HasMaxLength(88);
                });

            modelBuilder.Entity<Comment>(e => 
                {
                    e.Property(c => c.Content).HasDefaultValue(string.Empty);
                    e.Property(c => c.Rating).HasDefaultValue(0).IsRequired();
                });

            modelBuilder.Entity<Governments>(e =>
                {
                    e.HasIndex(g => new { g.AdminId, g.BranchId }).IsUnique();
                });

            modelBuilder.Entity<Plan>(e =>
                {
                    e.Property(p => p.Price).HasColumnType("decimal(18,2)");
                });

            modelBuilder.Entity<Cut>(e =>
                {
                    e.Property(c => c.Price).HasColumnType("decimal(18,2)");
                });
        }
    }
}