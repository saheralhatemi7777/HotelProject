using Newtonsoft.Json;
using Service_Layer.Dtos.BookingDto;
using Service_Layer.Dtos.RoomDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace Service_Layer.Servces.Roomservces
{
    public class RoomServces
    {
        private readonly HttpClient _client;

        public RoomServces()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:44308/")
            };
        }


        /// <summary>
        /// اضافة مكان جديد
        /// </summary>
        /// <param name="create"></param>
        /// <returns></returns>
        public async Task<bool> AddNewRooms(CreateRoomDto  create)
        {
            
            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(create),
                Encoding.UTF8,
                "application/json"
            );

            // إرسال الطلب إلى API
            var response = await _client.PostAsync("api/Rooms/CreateRoom", jsonContent);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }
            // التحقق من نجاح العملية
            return  true;
        }


        /// <summary>
        /// جلبي البيانات مع الفلترة
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task<List<RoomDto>> GetAllRoomAsync(RoomDto dto)
        {
            var query = new List<string>();

            if (dto.RoomNumber.HasValue)
                query.Add($"RoomNumber={dto.RoomNumber.Value}");

            if (!string.IsNullOrWhiteSpace(dto.Status))
                query.Add($"Status={Uri.EscapeDataString(dto.Status)}");

            if (!string.IsNullOrWhiteSpace(dto.Features))
                query.Add($"Features={Uri.EscapeDataString(dto.Features)}");

            if (!string.IsNullOrWhiteSpace(dto.RoomType))
                query.Add($"RoomType={Uri.EscapeDataString(dto.RoomType)}");

            if (!string.IsNullOrWhiteSpace(dto.Floor))
                query.Add($"Floor={Uri.EscapeDataString(dto.Floor)}");

            string url = "https://localhost:44308/api/Rooms/FilterRoomData";

            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<RoomDto>>(json);
        }

        /// <summary>
        /// تحويل بيانات المكان وتعبئتها في داتا تيبل
        /// </summary>
        /// <param name="Room"></param>
        /// <returns></returns>
        public DataTable ToDataTable(List<RoomDto> Room)
        {
            DataTable table = new DataTable();

            table.Columns.Add("roomId", typeof(Guid));
            table.Columns.Add("RoomNumber", typeof(string));
            table.Columns.Add("RoomType", typeof(string));
            table.Columns.Add("Floor", typeof(string));
            table.Columns.Add("Features", typeof(string));
            table.Columns.Add("ImageRoom", typeof(string));
            table.Columns.Add("RoomCapacity", typeof(string));
            table.Columns.Add("PriceRoom", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("Descreption", typeof(string));
            table.Columns.Add("UserName", typeof(string));


            foreach (var room in Room)
            {
                DataRow row = table.NewRow();

                row["roomId"] = room.roomId;
                row["RoomNumber"] = room.RoomNumber;
                row["RoomType"] = room.RoomType;
                row["Floor"] = room.Floor;
                row["Features"] = room.Features;
                row["ImageRoom"] = room.ImageRoom;
                row["RoomCapacity"] = room.RoomCapacity;
                row["PriceRoom"] = room.PriceRoom;
                row["Status"] = room.Status;
                row["Descreption"] = room.Descreption;
                row["UserName"] = room.UserName;

                table.Rows.Add(row);
            }


            return table;
        }

        /// <summary>
        /// عرض تفاصيل الاماكن
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<RoomDto> GetDetilsRoomAsync(Guid Id)
        {
            var response = await _client.GetAsync($"https://localhost:44308/api/Rooms/GetAllRoomsById?Id={Id}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<RoomDto>(json);
        }

        /// <summary>
        /// تعديل بيانات الغرفة
        /// </summary>
        /// <param name="update"></param>
        /// <returns></returns>
        public async Task<bool> UpdateRoomData(Guid? guid,UpdateRoomDto update)
        {
          

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(update),
                Encoding.UTF8,
                "application/json"
            );

            // إرسال الطلب إلى API
            var response = await _client.PutAsync($"api/Rooms/UpdateRooms?Id={guid}", jsonContent);
            if (!response.IsSuccessStatusCode) return false;
            // التحقق من نجاح العملية
            return true;
        }



        /// <summary>
        /// تعديل حالة الغرفة
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="Statuss"></param>
        /// <returns></returns>
        public async Task<bool> UpdateStatus(Guid Id, string Statuss)
        {
            // تجهيز البيانات للإرسال
            var payload = new
            {
                RoomId = Id,
                Status = Statuss
            };

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                "application/json"
            );

            // إرسال الطلب إلى API
            var response = await _client.PutAsync("https://localhost:44308/api/Rooms/UpdateStatus", jsonContent);
            if (!response.IsSuccessStatusCode) return false;
            // التحقق من نجاح العملية
            return true;
        }

        /// <summary>
        /// جلب البيانات حسب الرقم المعرف
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>

        public async Task<RoomDto> GetDetilsRoom(Guid? guid)
        {
            var response = await _client.GetAsync($"https://localhost:44308/api/Rooms/GetAllRoomsById?Id={guid}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<RoomDto>(json);
        }


        /// <summary>
        /// Validation
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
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
