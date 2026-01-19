using Hotel.Application.DTOs.GuestDto;
using Hotel.Application.DTOs.GuestDto.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IGuestsServces
    { 
        /// <summary>
        /// اضافة بيانات النزلاء
        /// </summary>
        /// <param name="create"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<Guid> CreateGuests(CreateGuestDtos create ,CancellationToken token = default);


        /// <summary>
        /// تعديل بيانات النزلاء
        /// </summary>
        /// <param name="guid"></param>
        /// <param name="update"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<bool> UpdateGuest(Guid guid,UpdateGuestDto update ,CancellationToken token = default);


        /// <summary>
        /// حذف بيانات النزلاء
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        Task<bool> DeleteGuest(Guid guid);


        /// <summary>
        /// جلب بيانات جميع النزلاء
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowGuestDtos>> GetGuest(CancellationToken token = default);


        /// <summary>
        /// جل بيانات النزيل حسب الرقم المعرف
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        Task<Guest> GetGuest(Guid guid);


        /// <summary>
        /// جلب بيانات النزيل حسب الاسم اختياري
        /// </summary>
        /// <param name="guName"></param>
        /// <returns></returns>
        Task<ShowGuestDtos> GetGuestByName(string guName);


        /// <summary>
        /// جلب بيانات النزلاء مع فلترة شامله للبيانات
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowGuestDtos>> FilteringData(FilterGuetsDto filter);

    }
}
