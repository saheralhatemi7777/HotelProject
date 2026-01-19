using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.ItemsDto.FiltringDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IitemsReposetory:IGenarcReposetory<Items>
    {
        //واجهات البناء الرئيسية

        /// <summary>
        /// فلترة
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowItemsDtos>> FilteringData(ShowAllItemsWithFilteringDataDto filter);

        /// <summary>
        /// واجهة عرض البيانات العنصر حسب رقم معرفة
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<Items> GetDetilstemsByIdAsync(int Id);
        /// <summary>
        /// جلب بيانات العنصر حسب الاسم
        /// </summary>
        /// <param name="Name"></param>
        /// <returns>تعيد بيانات العنصر</returns>
        Task<Items> GetDetilstemsByNameAsync(string Name);


    }
}
