using Hotel.Application.DTOs.BookingsDto;
using Hotel.Application.DTOs.BookingsDto.FilteringDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Infstructior.Serveces
{
    public class BookingServces : IBookServces
    {
        private readonly IBookingReposetory _reposetory;
        private readonly ApplicationDBContext _context;
        public BookingServces(ApplicationDBContext context, IBookingReposetory reposetory)
        {
            _context = context;
            _reposetory = reposetory;
        }

        public async Task<int> CreateBooking(CreateBookingDtos create, CancellationToken token = default)
        {

            var b = new Booking
            {
                RoomId = create.RoomId,
                GuestId = create.GuestId,
                BookingDate = create.BookingDate,
                CheckInDate = create.CheckInDate,
                CheckOutDate =create.CheckOutDate,
                balance =create.balance,
                StayDuration = create.StayDuration,
                Description = create.Description,
                Status = create.Status,
                PaymentStatus =create.PaymentStatus,
                PaymentMethod = create.PaymentMethod,
                UserId = create.UserId
            };
            await _reposetory.AddAsync(b);
            await _context.SaveChangesAsync();

            return b.BookingId;

        }

        public async Task<bool> DeleteBooking(int Id)
        {
            var booking = await _reposetory.GetAsync(Id);
            if (booking == null) return false;
            await _reposetory.DeleteAssync(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ShowBookingsDtos>> FilteringBookingData(FilteringBookingDataDto filtering)
        {
            var data= await _reposetory.FilteringBookingData(filtering);
            if(data is null) return null;
            return data;
        }

        public async Task<IEnumerable<Booking>> GetAllBooking()
        {
            return await _reposetory.GetAllAsync();
        }

        public async Task<IEnumerable<ShowBookingsDtos>> GetBookingAsync()
        {
            return await _reposetory.GetBookingAsync();
        }


        public async Task<bool> UpdateBooking(int Id, UpdateBookingDtos update, CancellationToken token = default)
        {
            var b = await _reposetory.GetAsync(Id);
            if (b != null) return false;

            b.RoomId =update.RoomId;
            b.GuestId =update.GuestId;
            b.StayDuration = update.StayDuration;
            b.Description = update.Description;
            b.PaymentStatus=update.PaymentStatus;
            b.balance = update.balance;
            b.PaymentMethod = update.PaymentMethod;
            b.BookingDate = update.BookingDate;
            b.CheckInDate = update.CheckInDate;
            b.CheckOutDate = update.CheckOutDate;
            b.UserId =update.UserId;

            await _reposetory.UpdateAsync(b);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateSatatusBooking(UpdateBookingStatusDto dto)
        {
            var data =await _reposetory.GetAsync(dto.BokingId);
            if (data is null) return false;
            data.Status = dto.Status;
           await _reposetory.UpdateAsync(data);
           await _context.SaveChangesAsync();
            return true;

        }

       public  async Task<ShowBookingsDtos> GetBookingByIdAsync(int Id)
        {
            return await _reposetory.GetBookingById(Id);
        }
    }
}
