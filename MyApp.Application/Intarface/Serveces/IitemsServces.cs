using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.ItemsDto.FiltringDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IitemsServces
    {
        /// <summary>
        /// اضافة عناصر جديده
        /// </summary>
        /// <param name="create"></param>
        /// <returns></returns>
        Task<int> CreateItemsAsync(AddStockItemDto create);


        /// <summary>
        /// تعديل بيانات العناصر
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="update"></param>
        /// <returns></returns>
        Task<bool> UpdateItemsAsync(int Id, UpdateStockItemDto update);


        /// <summary>
        /// حذف عناصر
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<bool> DeleteItemsAsync(int Id);


        /// <summary>
        /// عرض جميع العناصر 
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Items>> GetAllItemsAsync();

      /// <summary>
      /// جلب بيانات العنصر حسب الرقم المعرف 
      /// </summary>
      /// <param name="Id">ارسال رقم المعرف</param>
      /// <returns>يعيد العنصر الذي يحمل هذ الرقم</returns>
        Task<Items> GetDetilstemsByIdAsync(int Id);

        /// <summary>
        /// فلترة شامله لبيانات العناصر
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowItemsDtos>> FilteringData(ShowAllItemsWithFilteringDataDto filter);


        /// <summary>
        /// تعديل الوحدات عند العمل على جدول الحركة في المخزون
        /// </summary>
        /// <param name="items">كائن ارسال التغيرات</param>
        /// <returns>تعيد قيمه منطقية</returns>
        Task<bool> UpdateUnitOfItems(int Id,UpdateUnitOfItems items);

        /// <summary>
        /// خدمة جلب بيانات العنصر حسب الاٍســم
        /// </summary>
        /// <param name="Name"></param>
        /// <returns>تعيد كائن محمل ببيانات العنصر</returns>
        Task<Items> GetDetilstemsByNameServces(string Name);

    }
}
