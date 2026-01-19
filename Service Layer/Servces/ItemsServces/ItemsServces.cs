using Hotel.Application.DTOs.ItemsDto;
using Newtonsoft.Json;
using Service_Layer.Dtos.ItemsDto;
using Service_Layer.Dtos.RoomDto;
using Service_Layer.Dtos.StockMovementDto;
using Service_Layer.Servces.UserServsecs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Servces.ItemsServces
{
    public class ItemsServces: Pdf
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:44308/")
        };

        string _Token = "";

        /// <summary>
        /// داله بناء الخدمة
        /// </summary>
        /// <param name="token">تستقبل التوكن من الواجهة السابقة </param>
        /// <exception cref="ArgumentException"></exception>
        public ItemsServces(string token)
        {
            _Token = token;
            if (string.IsNullOrWhiteSpace(_Token))
                throw new ArgumentException("Token is required");

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _Token);
        }

      
        /// <summary>
        /// اضافة بيانات عناصر جديدة
        /// </summary>
        /// <param name="add">كائن محمل بالبيانات للحفظ في قاعدة البيانات</param>
        /// <returns>تعيد قيمه منطقيه</returns>
        public async Task<bool> AddNewItemsServces(AddStockItemDto add)
        {
            var jsonContact = new StringContent(
                JsonConvert.SerializeObject(add),
                Encoding.UTF8,
                 "application/json");

            var response = await _client.PostAsync($"api/Items/CreateItems",jsonContact);
            if (!response.IsSuccessStatusCode) return false;
            return true;
        }

        /// <summary>
        /// تعديل بيانات العناصر 
        /// </summary>
        /// <param name="add">كائن محمل ببيانات  التعديل</param>
        /// <returns>ارجاع قيمه منطقية نعم او لا</returns>
        public async Task<bool> UpdateItemsServces(UpdateStockItemDto add)
        {
            var jsonContact = new StringContent(
                JsonConvert.SerializeObject(add),
                Encoding.UTF8,
                 "application/json");

            var response = await _client.PutAsync($"api/Items/Updateitems?Id={add.Id}", jsonContact);
            if (!response.IsSuccessStatusCode) return false;
            return true;
        }


        /// <summary>
        /// تعديل بيانات السعر في المخزن عند استخدام منتجات
        /// </summary>
        /// <param name="add"></param>
        /// <returns>تعيد قيمه منطقيه بحال كان الطلب صحيح</returns>
        public async Task<bool> UpdateUnitOfItemsServces(UpdateUnitOfItem add)
        {
            var jsonContact = new StringContent(
                JsonConvert.SerializeObject(add),
                Encoding.UTF8,
                 "application/json");

            var response = await _client.PutAsync($"api/Items/UpdateUnitOfitems?Id={add.ItemId}", jsonContact);
            if (!response.IsSuccessStatusCode) return false;
            return true;
        }

        /// <summary>
        /// حذف بيانات العنصر 
        /// </summary>
        /// <param name="Id">يحمل بيانات رقم العنصر</param>
        /// <returns>اذا تم الحذف تعيد قيمه منطقية نعم واذا حطاء تعيد لا</returns>
        public async Task<bool> DeleteItemsServces(int Id)
        {
           
            var response = await _client.DeleteAsync($"api/Items/DeleteItems?Id={Id}");
            if (!response.IsSuccessStatusCode) return false;
            return true;
        }


        /// <summary>
        /// عرض بيانات المنتجات بالكامل
        /// </summary>
        /// <returns>يرجع جميع المنتجات</returns>
        public async Task<List<ShowItemsDto>> GetAllItems(ShowAllItemsWithFilteringDataDto filter)
        {
            var query = new List<string>();
            if (!string.IsNullOrEmpty(filter.Name))
                query.Add($"Name={Uri.EscapeDataString(filter.Name)}");
            if (filter.Unit.HasValue)
                query.Add($"Unit={filter.Unit.Value}");

            if (filter.ProductPrice.HasValue)
                query.Add($"ProductPrice={filter.ProductPrice.Value}");
            string url = "https://localhost:44308/api/Items/GetAllItemsWithFiltering";

            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ShowItemsDto>>(json);
        }

        /// <summary>
        /// جلب البيانات حسب رقم العنصر
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShowItemsDto> GetDetilsItemsById(int? Id)
        {
           
            var response = await _client.GetAsync($"api/Items/GetDetilsItemsById?Id={Id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();

                return JsonConvert.DeserializeObject<ShowItemsDto>(json);
            }
            else
            {
                return null;
            }
        }


        /// <summary>
        /// جلب البيانات حسب رقم العنصر
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShowItemsDto> GetDetilsItemsByNameServces(string Name)
        {

            var response = await _client.GetAsync($"api/Items/GetDetilsItemsByName?Name={Name}");
            if (response.IsSuccessStatusCode)
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ShowItemsDto>(json);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// تحويل البيانات الى حقيبة منفصله للتعامل معها اذا انقط الانترنت مثلا لا تروح البيانات بشكب سريع
        /// </summary>
        /// <param name="dto">كائن ملي بالبيانات يتم تخزينها في الحقيبة</param>
        /// <returns>يرجع جميع البيانات</returns>
        public DataTable ToDataTable(List<ShowItemsDto> dto)
        {
            DataTable table = new DataTable();

            table.Columns.Add("ItemId", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Unit", typeof(int));
            table.Columns.Add("ProductPrice", typeof(int));
            table.Columns.Add("ProductionDate", typeof(DateTime));
            table.Columns.Add("ExpirationDate", typeof(DateTime));
            table.Columns.Add("Total", typeof(int));



            foreach (var item in dto)
            {
                int total = item.Unit * item.ProductPrice;
                table.Rows.Add(item.Id, item.Name, item.Unit,item.ProductPrice,item.ProductionDate,item.ExpirationDate, total);
            }
            return table;
        }

        // Overload لقبول كائن واحد
        public DataTable ToDataTable(ShowItemsDto stock)
        {
            return ToDataTable(new List<ShowItemsDto> { stock });
        }


        /// <summary>
        /// عمل تحققات وفلديت للبيانات
        /// </summary>
        /// <param name="values">ارسال الكائن المراد التحقق منه</param>
        /// <returns>تعيد قيمه منطقية نعم او لا في حال نقص او اكتمال البيانات</returns>
        public bool NotFoundData(params string[] values)
        {
            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
