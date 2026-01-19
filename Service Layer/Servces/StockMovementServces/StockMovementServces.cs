using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Service_Layer.Dtos.StockMovementDto;
using Service_Layer.Servces.UserServsecs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace Service_Layer.Servces.StockMovementServces
{
    public class StockMovementServces: Pdf
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:44308/")
        };

        string _Token = "";
        public StockMovementServces(string token)
        {
            _Token = token;
            if (string.IsNullOrWhiteSpace(_Token))
                throw new ArgumentException("Token is required");

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _Token);
        }

        /// <summary>
        /// اضافة بيانات جديدة
        /// </summary>
        /// <param name="add"></param>
        /// <returns>تعيد قيمه منطقية</returns>
        public async Task<bool> AddNewStockMovementServces(AddNewStockMovementDto add)
        {
            var JsonContact = new StringContent(JsonConvert.SerializeObject(add),Encoding.UTF8,"application/json");

            var response = await _client.PostAsync($"api/StockMovement/CreateStockMovement",JsonContact);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// عرض بيانات حركات المخزون
        /// </summary>
        /// <returns>تعديل كائن محمل ببيانات المخزون</returns>
        public async Task<List<ShowStockMovementDto>> GetAllStockMovementServces(FilterStockMovementDto filter)
        {
            var query = new List<string>();
            if (!string.IsNullOrEmpty(filter.ItemName))
                query.Add($"ItemName={Uri.EscapeDataString(filter.ItemName)}");

            if (filter.Quantity.HasValue)
                query.Add($"Quantity={filter.Quantity}");

            if (!string.IsNullOrEmpty(filter.UserName))
                query.Add($"UserName={Uri.EscapeDataString(filter.UserName)}");

            string url = "api/StockMovement/GetAllStockMovement";
            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync($"{url}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ShowStockMovementDto>>(json);
        }

        /// <summary>
        /// جلب بيانات حسب الرقم المعرف
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ShowStockMovementDto> GetDetilsStockMovementByIdServces(int Id)
        {
            string url = $"api/StockMovement/GetDetilsStockMovementById?Id={Id}";
            
            var response = await _client.GetAsync($"{url}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ShowStockMovementDto>(json);
        }

        /// <summary>
        /// تحميل جميع البيانات الى الحقيبة لتعامل مع البيانات وعرضها بدون تاثر اذا انقطع الاتصال بالواجهة مثلا
        /// </summary>
        /// <param name="Stock"></param>
        /// <returns>تعيد لي بيانات مكستمه</returns>
        public DataTable ToDataTable(List<ShowStockMovementDto> stockList)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("ItemName", typeof(string));
            table.Columns.Add("Type", typeof(string));
            table.Columns.Add("Quantity", typeof(int));
            table.Columns.Add("Note", typeof(string));
            table.Columns.Add("Date", typeof(DateTime));
            table.Columns.Add("UserName", typeof(string));

            foreach (var stock in stockList)
            {
                table.Rows.Add(stock.Id, stock.ItemName, stock.Type, stock.Quantity,
                    stock.Note, stock.Date, stock.UserName);
            }

            return table;
        }

        // Overload لقبول كائن واحد
        public DataTable ToDataTable(ShowStockMovementDto stock)
        {
            return ToDataTable(new List<ShowStockMovementDto> { stock });
        }

       
    }
}
