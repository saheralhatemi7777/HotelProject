using Hotel.Domen.Entitys;
using Hotel.Infstructior.Migrations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Data
{
    public class ApplicationDBContext:DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Guest> guests { get; set; }
        public DbSet<Rooms> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Items> Items { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) :base(options) {  }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            base.OnModelCreating(modelBuilder);

          

            // العلاقة بين Guests و Employee
            modelBuilder.Entity<Guest>()
                .HasOne(e => e.Users)
                .WithMany(d => d.Guests)
                .HasForeignKey(e => e.UserId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة بين Users و Roles
           

            // العلاقة بين Rooms و Users
            modelBuilder.Entity<Rooms>()
                .HasOne(e => e.users)
                .WithMany(d => d.Rooms)
                .HasForeignKey(e => e.UserId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة بين Bookings و Rooms
            modelBuilder.Entity<Booking>()
                .HasOne(e => e.Room)
                .WithMany(d => d.Bookings)
                .HasForeignKey(e => e.RoomId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);

            // العلاقة بين Bookings و Guest
            modelBuilder.Entity<Booking>()
                .HasOne(e => e.Guest)
                .WithMany(d => d.Bookings)
                .HasForeignKey(e => e.GuestId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);


            // العلاقة بين Bookings و Employees
            modelBuilder.Entity<Booking>()
                .HasOne(e => e.Users)
                .WithMany(d => d.bookings)
                .HasForeignKey(e => e.UserId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockMovement>()
                .HasOne(e => e.Item)
                .WithMany(d => d.StockMovements)
                .HasForeignKey(e => e.ItemId) // FK اسم المفتاح
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StockMovement>()
              .HasOne(e => e.Users)
              .WithMany(d => d.stocks)
              .HasForeignKey(e => e.UserId) // FK اسم المفتاح
              .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
