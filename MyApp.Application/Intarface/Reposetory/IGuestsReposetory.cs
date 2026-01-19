using Hotel.Application.DTOs.GuestDto;
using Hotel.Application.DTOs.GuestDto.FilteringDataDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IGuestsReposetory:IGenarcReposetory<Guest>
    {

        /// <summary>
        /// جلب جميع العملاء
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<ShowGuestDtos>> GetAllguest();

        /// <summary>
        /// فلترة
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowGuestDtos>> FilteringData(FilterGuetsDto filter);


        /// <summary>
        /// حسب الاسم اختياري
        /// </summary>
        /// <param name="guName"></param>
        /// <returns></returns>
        Task<ShowGuestDtos> GetGuestByName(string guName);




    }
}
