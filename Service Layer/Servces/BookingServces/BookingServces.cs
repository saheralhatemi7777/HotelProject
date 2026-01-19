using Hotel.ServiceLayer.Dtos.BookingDto.FilteringDto;
using Newtonsoft.Json;
using Service_Layer.Dtos.BookingDto;
using Service_Layer.Dtos.StockMovementDto;
using Service_Layer.Servces.UserServsecs;
using System.Data;
using System.Text;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace Service_Layer.Servces.BookingServces
{
    public class BookingServces:Pdf
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:44308/")
        };

        string _Token = "";
        public BookingServces(string token)
        {
            _Token = token;
            if (string.IsNullOrWhiteSpace(_Token))
                throw new ArgumentException("Token is required");

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _Token);
        }
        /// <summary>
        /// اضافة بيانات حجز جديدة
        /// </summary>
        /// <param name="create">ارسال كائن محمل بالبيانات</param>
        /// <returns> يقوم بارجاع رقم الحجز الحالي</returns>
        public async Task<int> AddNewBookingServces(CreateBookingDtos create)
        {
            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(create),
                Encoding.UTF8
                , "application/json");

            var response = await _client.PostAsync("api/Bookings/CreateBooking",jsonContent);
            if (!response.IsSuccessStatusCode)
            {
                return -1;
            }

            var resultString = await response.Content.ReadAsStringAsync();
            int bookingId = int.Parse(resultString);
            return bookingId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Bk"></param>
        /// <returns></returns>
        public async Task<List<ShowBookingsDtos>> GetAllBookings(FilteringBookingDataDto Bk)
        {
            var query = new List<string>();

            if (Bk.RoomNumber > 0)
                query.Add($"RoomNumber={Bk.RoomNumber}");

            if (!string.IsNullOrWhiteSpace(Bk.GuestName))
                query.Add($"GuestName={Uri.EscapeDataString(Bk.GuestName)}");

            if (!string.IsNullOrWhiteSpace(Bk.UserName))
                query.Add($"UserName={Uri.EscapeDataString(Bk.UserName)}");

            if (!string.IsNullOrWhiteSpace(Bk.Status))
                query.Add($"Status={Uri.EscapeDataString(Bk.Status)}");

            if (!string.IsNullOrWhiteSpace(Bk.PaymentStatus))
                query.Add($"PaymentStatus={Uri.EscapeDataString(Bk.PaymentStatus)}");

            if (!string.IsNullOrWhiteSpace(Bk.PaymentMethod))
                query.Add($"PaymentMethod={Uri.EscapeDataString(Bk.PaymentMethod)}");

            if (!string.IsNullOrWhiteSpace(Bk.Description))
                query.Add($"Description={Uri.EscapeDataString(Bk.Description)}");

            string url = "api/Bookings/FilteringBookingData";
            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ShowBookingsDtos>>(json);
        }


   
        /// <summary>
        /// عرض بيانات الحجز حسب رقم الحجز
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>

        public async Task<ShowBookingsDtos> GetBookingsDetilsById(int Id)
        {
            var response = await _client.GetAsync($"https://localhost:44308/api/Bookings/GetBookingbById?Id={Id}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ShowBookingsDtos>(json);
        }

        public async Task<bool> UpdateBookingstatus(UpdateBookingStatusDto update)
        {
            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(update),
                Encoding.UTF8
                , "application/json");
            var response =await _client.PutAsync($"api/Bookings?Id={update.BokingId}", jsonContent);
            if (!response.IsSuccessStatusCode) return false;
            return true;
        }


        public DataTable ToDataTable(List<ShowBookingsDtos> bookings,string status)
        {

            DataTable table = new DataTable();

            table.Columns.Add("BookingId", typeof(int));
            table.Columns.Add("RoomId", typeof(Guid));
            table.Columns.Add("RoomNumber", typeof(int));
            table.Columns.Add("GuestName", typeof(string));
            table.Columns.Add("BookingDate", typeof(string));
            table.Columns.Add("CheckInDate", typeof(string));
            table.Columns.Add("CheckOutDate", typeof(string));
            table.Columns.Add("Status", typeof(string));
            table.Columns.Add("balance", typeof(int));
            table.Columns.Add("price", typeof(int));
            table.Columns.Add("PaymentStatus", typeof(string));
            table.Columns.Add("PaymentMethod", typeof(string));
            table.Columns.Add("StayDuration", typeof(int));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("EmployeeName", typeof(string));

            foreach (var book in bookings)
            {
                if (book.Status == status)
                {
                    table.Rows.Add(
                        book.BookingId,
                        book.RoomId,
                        book.RoomNumber ?? 0,
                        book.GuestName,
                        book.BookingDate.ToString("yyyy/MM/dd"),
                        book.CheckInDate.ToString("yyyy/MM/dd"),
                        book.CheckOutDate.ToString("yyyy/MM/dd"),
                        book.Status,
                        book.balance,
                        book.Price,
                        book.PaymentStatus,
                        book.PaymentMethod,
                        book.StayDuration,
                        book.Description ?? string.Empty,
                        book.UserName

                );
                }
            }

            return table;
        }

        // Overload لقبول كائن واحد
        public DataTable ToDataTable(ShowBookingsDtos stock)
        {
            return ToDataTable(new List<ShowBookingsDtos> { stock },"");
        }

        //validation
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
