using Hotel.Application.DTOs.InventoryDto;
using Hotel.Application.DTOs.StockMovementDto;
using Hotel.Domen.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.Intarface.Reposetory
{
    public interface IStockMovementReposetory : IGenarcReposetory<StockMovement>
    {

        /// <summary>
        /// عرض بيانات الحركة للمخزون مع فلترة للبيانات
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        Task<IEnumerable<ShowStockMovementDto>> GetStockMovementAsync(FilterStockMovementDto filter);

        /// <summary>
        /// جلب البيانات حسب الرقم المعرف
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<ShowStockMovementDto> GetDetilsStockMovementByIdAsync(int Id);
    }
}
