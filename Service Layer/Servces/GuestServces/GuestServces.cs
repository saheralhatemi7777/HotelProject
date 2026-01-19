using Hotel.Application.DTOs.GuestDto;
using Newtonsoft.Json;
using Service_Layer.Dtos.GuestDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace Service_Layer.Servces.GuestServces
{
    public class GuestServces
    {
        private readonly HttpClient _client;
        public GuestServces()
        {
            _client = new HttpClient();
            _client.BaseAddress = new Uri("https://localhost:44308/");
        }


        /// <summary>
        /// اضفة نزلاء 
        /// </summary>
        /// <param name="addNew">ارسال كائن محمل بالبيانات الجديدة</param>
        /// <returns></returns>
        public async Task<bool> AddNewGuestServces(AddNewGuestDto addNew)
        {
            var jsonContent = new StringContent(
                            JsonConvert.SerializeObject(addNew),
                            Encoding.UTF8
                            , "application/json");
            var response = await _client.PostAsync($"api/Guest/CreateGuest", jsonContent);
            if (!response.IsSuccessStatusCode)
                return false;

           
            return true;
        }

        /// <summary>
        /// تعديل بيانات النزلاء
        /// </summary>
        /// <param name="Id">جلب البيانات حسب الرقم المعرف</param>
        /// <param name="Update">ارسال البيانات بعد التعديل</param>
        /// <returns></returns>
        public async Task<bool> UpdateGuestServces(Guid? Id,UpdateGuestDtos Update)
        {
            var jsonContent = new StringContent(
                            JsonConvert.SerializeObject(Update),
                            Encoding.UTF8
                            , "application/json");
            var response = await _client.PutAsync($"api/Guest/UpdateGuest?Id={Id}",jsonContent);
            if(!response.IsSuccessStatusCode)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// عرض بيانات النزلاء حسب اسم النزيل
        /// </summary>
        /// <param name="Name">ارسال اسم المستخدم لجلب بياناته وربطها بالحجز</param>
        /// <returns>يعيد البيانات حسب اسم النزيل</returns>
        public async Task<ShowGuestDtos> GetGuestDetilServcesByName(string Name)
        {
            var response = await _client.GetAsync($"api/Guest/GetGuestByName?Gname={Name}");
            if (response.IsSuccessStatusCode is false)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ShowGuestDtos>(json);
            }
        }

        /// <summary>
        /// عرض البيانات حسب الرقم المعرف
        /// </summary>
        /// <param name="Id">ارسال رقم العميل لعرض بياناته</param>
        /// <returns>يعيد بيانات النزيل </returns>
        public async Task<ShowGuestDtos> GetGuestDetilServcesById(Guid? Id)
        {
            var response = await _client.GetAsync($"api/Guest/GetGuestById?Id={Id}");
            if (response.IsSuccessStatusCode is false)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ShowGuestDtos>(json);
            }
        }

        /// <summary>
        /// عرض بيانات جميع النزلاء
        /// </summary>
        /// <param name="Name">ارسال بيانات النزيل للفلترة</param>
        /// <returns>يعيد البيانات حسب الفلتر المطلوب</returns>
        public async Task<List<ShowGuestDtos>> GetAllGuestServces(FilterGuetsDto filter)
        {

            var query = new List<string>();
            if (!string.IsNullOrEmpty(filter.Name))
                query.Add($"Name={Uri.EscapeDataString(filter.Name)}");
            if (!string.IsNullOrEmpty(filter.Email))
                query.Add($"Email={Uri.EscapeDataString(filter.Email)}");

            if (!string.IsNullOrEmpty(filter.PhoneNumber))
                query.Add($"PhoneNumber={Uri.EscapeDataString(filter.PhoneNumber)}");

            if (filter.IdentificationNumber.HasValue)
                query.Add($"IdentificationNumber=filter.IdentificationNumber)");

            if (!string.IsNullOrEmpty(filter.Address))
                query.Add($"Address={Uri.EscapeDataString(filter.Address)}");

            if (!string.IsNullOrEmpty(filter.IDType))
                query.Add($"IDType={Uri.EscapeDataString(filter.IDType)}");



            string url = "api/Guest/GetAllGuestWithFilteringData";
            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            if (response.IsSuccessStatusCode is false)
            {
                return null;
            }
            else
            {
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<ShowGuestDtos>>(json);
            }
        }

        /// <summary>
        /// تحويل البيانات الى جداول جاهزه لتكون اكثر سلاسه في التعامل وعند الانقطاع عن ال APi
        /// </summary>
        /// <param name="guest">ارسال البيانات لتحويلها لخزنه منفصلة تعمل بدون اتصال بال اي بي اي تسمى  DataTable</param>
        /// <returns>تعيد البيانات داخل هذ الادة مغلفة جاهزه للاستخدام</returns>
        public DataTable ToDataTable(List<ShowGuestDtos> guest)
        {
            DataTable table = new DataTable();

            table.Columns.Add("GuestsId", typeof(Guid));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("PhoneNumber", typeof(string));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("Gendar", typeof(bool));
            table.Columns.Add("CountPersons", typeof(int));
            table.Columns.Add("IdentificationNumber", typeof(int));
            table.Columns.Add("IDType", typeof(string));
            table.Columns.Add("EmployeeName", typeof(string));


            foreach (var G in guest)
            {
                table.Rows.Add(G.GuestsId, G.Name, G.Email, G.PhoneNumber, G.Address, G.Gendar, G.CountPersons, G.IdentificationNumber,G.IDType,G.EmployeeName);
            }

            return table;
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
