using Hotel.Application.DTOs.BookingsDto;
using Hotel.Application.DTOs.BookingsDto.FilteringDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IBookServces
    {

        /// <summary>
        /// اضافة بيانات الحجز
        /// </summary>
        /// <param name="create"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<int> CreateBooking(CreateBookingDtos create, CancellationToken token = default);

        /// <summary>
        /// تعديل بيانات الحجز
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="update"></param>
        /// <param name="token"></param>
        /// <returns></returns>


        Task<bool> UpdateBooking(int Id,UpdateBookingDtos update, CancellationToken token = default);

        /// <summary>
        /// حذف بيانات الحجز
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<bool> DeleteBooking(int Id);

        /// <summary>
        /// جلب بيانات الحجز حسب الرقم المعرف
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShowBookingsDtos> GetBookingByIdAsync(int Id);

        /// <summary>
        /// (جلب جميع بيانات الحجوزات بدون الربط    (اختياري
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Booking>> GetAllBooking();

        /// <summary>
        /// جلب جميع بيانات الحجوزات مع ربط 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ShowBookingsDtos>> GetBookingAsync();

        /// <summary>
        /// جلب جميع بيانات الحجوزات مع الفلترة الشامله للبيانات 
        /// </summary>
        /// <param name="filtering"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowBookingsDtos>> FilteringBookingData(FilteringBookingDataDto filtering);

        /// <summary>
        /// تعديل بيانات الحجوزات
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<bool> UpdateSatatusBooking(UpdateBookingStatusDto dto);



    }
}
