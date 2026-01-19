using Hotel.Application.DTOs.BookingsDto;
using Hotel.Application.DTOs.BookingsDto.FilteringDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Reposetory
{
    public class BookingReposetory:GenarcReposetory<Booking>,IBookingReposetory
    {
        public BookingReposetory(ApplicationDBContext context):base(context) { }

        public async Task<IEnumerable<ShowBookingsDtos>> FilteringBookingData(FilteringBookingDataDto filter)
        {
            var query = _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .Include(b => b.Users)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.GuestName))
                query = query.Where(e => e.Guest.Name.StartsWith(filter.GuestName));

            if (filter.RoomNumber.HasValue)
                query = query.Where(e => e.Room.RoomNumber == filter.RoomNumber);

            if (!string.IsNullOrEmpty(filter.UserName))
                query = query.Where(e => e.Users.Name.StartsWith(filter.UserName));

            if (!string.IsNullOrEmpty(filter.PaymentStatus))
                query = query.Where(e => e.PaymentStatus.StartsWith(filter.PaymentStatus));

            if (filter.StayDuration.HasValue)
                query = query.Where(e => e.StayDuration == filter.StayDuration);

            return query.Select(g => new ShowBookingsDtos
            {
                BookingId = g.BookingId,
                RoomId = g.RoomId,
                RoomNumber = g.Room.RoomNumber,
                GuestName = g.Guest.Name,
                BookingDate = g.BookingDate,
                CheckInDate = g.CheckInDate,
                CheckOutDate = g.CheckOutDate,
                Status = g.Status,
                balance=g.balance,
                price =g.Room.PriceRoom,
                PaymentStatus = g.PaymentStatus,
                PaymentMethod = g.PaymentMethod,
                StayDuration = g.StayDuration,
                Description = g.Description,
                UserName = g.Users.Name + " " + g.Users.LastName
            });
}

        public async Task<IEnumerable<ShowBookingsDtos>> GetBookingAsync()
        {
            var Bookings = await _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Users)
                .Include(b => b.Guest)
                .Select(g => new ShowBookingsDtos
                {
                    BookingId = g.BookingId,
                    RoomNumber = g.Room.RoomNumber,
                    GuestName = g.Guest.Name,
                    BookingDate = g.BookingDate,
                    CheckInDate = g.CheckInDate,
                    CheckOutDate = g.CheckOutDate,
                    Status = g.Status,
                    balance = g.balance,
                    price = g.Room.PriceRoom,
                    PaymentStatus = g.PaymentStatus,
                    PaymentMethod = g.PaymentMethod,
                    StayDuration = g.StayDuration,
                    Description = g.Description,
                    UserName = g.Users.Name + " " + g.Users.LastName
                }).ToListAsync();
        return Bookings;
        }

        public async Task<ShowBookingsDtos> GetBookingById(int Id)
        {
            var booking =await _context.Bookings.Where(b=>b.BookingId ==Id)
                .Include(b => b.Room)
                .Include(b => b.Users)
                .Select(g => new ShowBookingsDtos
                {
                    BookingId = g.BookingId,
                    RoomId = g.Room.RoomId,
                    RoomNumber =g.Room.RoomNumber,
                    GuestName = g.Guest.Name, 
                    BookingDate = g.BookingDate,
                    CheckInDate = g.CheckInDate,
                    CheckOutDate = g.CheckOutDate,
                    Status = g.Status,
                    PaymentMethod= g.PaymentMethod,
                    balance = g.balance,
                    price=g.Room.PriceRoom,
                    PaymentStatus = g.PaymentStatus,
                    Description = g.Description,
                    UserName =g.Users.Name + g.Users.LastName,
                    StayDuration =g.StayDuration,
                    
                }).FirstOrDefaultAsync();

            return  booking;
        }
    }
}
