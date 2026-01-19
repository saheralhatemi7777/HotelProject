using Newtonsoft.Json;
using Service_Layer.Dtos.UserDto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace Service_Layer.Servces.UserServsecs
{
    /// <summary>
    /// خدمة للتعامل مع بيانات المستخدمين عبر API
    /// </summary>
    public class UsersServces
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl = "https://localhost:44308/";
        private readonly string _Tokin;
        /// <summary>
        /// تهيئة الخدمة مع التوكن
        /// </summary>
        /// <param name="token">JWT للمصادقة</param>
        public UsersServces(string token)
        {
            _Tokin = token;
            if (string.IsNullOrWhiteSpace(_Tokin))
                throw new ArgumentException("Token is required", nameof(_Tokin));

            _client = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };

            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _Tokin);
        }

        #region Users Data

        /// <summary>
        /// جلب بيانات المستخدمين مع فلترة ديناميكية
        /// </summary>
        public async Task<List<UsersDataDto>> GetUsersAsync(UsersDataDto filter)
        {
            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(filter.Name)) query.Add($"Name={Uri.EscapeDataString(filter.Name)}");
            if (!string.IsNullOrWhiteSpace(filter.LastName)) query.Add($"LastName={Uri.EscapeDataString(filter.LastName)}");
            if (!string.IsNullOrWhiteSpace(filter.Email)) query.Add($"Email={Uri.EscapeDataString(filter.Email)}");
            if (!string.IsNullOrWhiteSpace(filter.Phone)) query.Add($"Phone={Uri.EscapeDataString(filter.Phone)}");
            if (!string.IsNullOrWhiteSpace(filter.Address)) query.Add($"Address={Uri.EscapeDataString(filter.Address)}");
            if (!string.IsNullOrWhiteSpace(filter.Role)) query.Add($"Role={Uri.EscapeDataString(filter.Role)}");
            if (filter.Salary.HasValue) query.Add($"Salary={filter.Salary}");
            if (!string.IsNullOrWhiteSpace(filter.Department)) query.Add($"Department={Uri.EscapeDataString(filter.Department)}");

            string url = "api/Users/GetAllUsersServcesWithFiltering";
            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            var response = await _client.GetAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<List<UsersDataDto>>(json) ?? new List<UsersDataDto>();
        }

        /// <summary>
        /// تحويل قائمة المستخدمين إلى DataTable للعرض في Windows Forms
        /// </summary>
        public DataTable ToDataTable(List<UsersDataDto> users)
        {
            DataTable table = new DataTable();
            table.Columns.Add("UsersId", typeof(Guid));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("LastName", typeof(string));
            table.Columns.Add("Email", typeof(string));
            table.Columns.Add("Phone", typeof(string));
            table.Columns.Add("Address", typeof(string));
            table.Columns.Add("Role", typeof(string));
            table.Columns.Add("Salary", typeof(int));
            table.Columns.Add("Department", typeof(string));
            table.Columns.Add("UserImage", typeof(string));

            foreach (var user in users)
            {
                table.Rows.Add(
                    user.UsersId,
                    user.Name,
                    user.LastName,
                    user.Email,
                    user.Phone,
                    user.Address,
                    user.Role,
                    user.Salary ?? 0,
                    user.Department ?? "لا يوجد",
                    user.UserImage ?? "NotFound"
                );
            }

            return table;
        }

        #endregion

        #region CRUD Operations

        /// <summary>
        /// إضافة مستخدم جديد
        /// </summary>
        public async Task<bool> AddNewUserServices(AddNewUserDto add)
        {
            if (add == null) return false;

            var jsonContent = new StringContent(
                JsonConvert.SerializeObject(add),
                Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("api/Users/CreateUsers", jsonContent).ConfigureAwait(false);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// حذف مستخدم
        /// </summary>
        public async Task<bool> DeleteUserServces(Guid id)
        {
            var response = await _client.DeleteAsync($"api/Users/DeleteUser?Id={id}").ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// جلب بيانات مستخدم حسب ID
        /// </summary>
        public async Task<UsersDataDto> GetUserDetilServces(Guid id)
        {
            var response = await _client.GetAsync($"api/Users/GetUsersBiIdServces?Id={id}").ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<UsersDataDto>(json);
        }

        /// <summary>
        /// جلب بيانات مستخدم حسب الاسم
        /// </summary>
        public async Task<UsersDataDto> GetUserDetilServcesByName(string name)
        {
            var response = await _client.GetAsync($"api/Users/GetAllUsersServcesByName?name={Uri.EscapeDataString(name)}").ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return JsonConvert.DeserializeObject<UsersDataDto>(json);
        }

        /// <summary>
        /// تعديل بيانات مستخدم
        /// </summary>
        public async Task<bool> UpdateUserServces(Guid id, UpdateUserDto data)
        {
            if (data == null) return false;

            var jsonContent = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
            var response = await _client.PutAsync($"api/Users/UpdateUsersData?Id={id}", jsonContent).ConfigureAwait(false);

            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Validation

        /// <summary>
        /// التحقق من اكتمال البيانات
        /// </summary>
        public bool NotFoundData(params string[] values)
        {
            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value)) return true;
            }
            return false;
        }

        /// <summary>
        /// التحقق من صحة البريد الإلكتروني
        /// </summary>
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var mail = new MailAddress(email);
                return mail.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
