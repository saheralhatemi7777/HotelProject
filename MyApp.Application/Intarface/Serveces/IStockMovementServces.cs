using Hotel.Application.DTOs.InventoryDto;
using Hotel.Application.DTOs.ItemsDto;
using Hotel.Application.DTOs.StockMovementDto;
using Hotel.Domen.Entitys;

namespace Hotel.Application.Intarface.Serveces
{
    public interface IStockMovementServces
    {
        /// <summary>
        /// اضافة بيانات فاتورة جديدة
        /// </summary>
        /// <param name="create"></param>
        /// <returns></returns>
        Task<int> CreateAsync(AddStockMovementDto create);

        /// <summary>
        /// تعديل بيانات الحركة
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="update"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(int Id, UpdateStockMovementDto update);

        /// <summary>
        /// حذف بيانات الفاتورة
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int Id);


       

        /// <summary>
        /// فلترة البيانات بالكامل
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
