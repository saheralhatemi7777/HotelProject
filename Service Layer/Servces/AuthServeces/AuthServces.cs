using Newtonsoft.Json;
using Service_Layer.Dtos.Auth;
using System;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Servces.AuthServeces
{
    public class AuthServces : IDisposable
    {
        private readonly HttpClient _httpClient;

        public AuthServces()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:44308/")
            };
        }

        /// <summary>
        /// تسجيل دخول المستخدم
        /// </summary>
        public async Task<LoginResponseDto?> LoginAsync(LoginDto login)
        {
            if (login == null)
                throw new ArgumentNullException(nameof(login));

            try
            {
                var content = CreateJsonContent(login);

                var response = await _httpClient.PostAsync("api/auth/login", content);

                if (!response.IsSuccessStatusCode)
                    return null;

                var json = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<LoginResponseDto>(json);
            }
            catch
            {
                // يفضّل تسجيل الخطأ (Logging)
                return null;
            }
        }

        /// <summary>
        /// تعديل كلمة المرور
        /// </summary>
        public async Task<bool> EditPasswordAsync(RequestEditUserPassword request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            try
            {
                var content = CreateJsonContent(request);

                var response = await _httpClient.PutAsync("api/auth", content);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                // يفضّل تسجيل الخطأ
                return false;
            }
        }

        /// <summary>
        /// إنشاء محتوى JSON موحد
        /// </summary>
        private static StringContent CreateJsonContent(object data)
        {
            return new StringContent(
                JsonConvert.SerializeObject(data),
                Encoding.UTF8,
                "application/json");
        }

        /// <summary>
        /// التحقق من وجود قيم فارغة
        /// </summary>
        public static bool HasEmptyValues(params string[] values)
        {
            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// التحقق من صحة البريد الإلكتروني
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                return new MailAddress(email).Address == email;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
