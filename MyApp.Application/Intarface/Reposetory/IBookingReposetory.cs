using Hotel.Application.DTOs.BookingsDto;
using Hotel.Application.DTOs.BookingsDto.FilteringDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IBookingReposetory:IGenarcReposetory<Booking>
    {

        /// <summary>
        /// جلب بيانات الحجوزات
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ShowBookingsDtos>> GetBookingAsync();

        /// <summary>
        /// جلب مع فلترة البيانات
        /// </summary>
        /// <param name="filtering"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowBookingsDtos>> FilteringBookingData(FilteringBookingDataDto filtering);


        Task<ShowBookingsDtos> GetBookingById(int Id);
        

    }
}
