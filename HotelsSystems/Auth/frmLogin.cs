using HotelsSystem;
using HotelsSystem.Users;
using HotelsSystems.Users;
using Service_Layer.Dtos.Auth;
using Service_Layer.Servces.AuthServeces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Auth
{
    public partial class frmLogin : Form
    {
        private readonly AuthServces _authServices;
        private LoginResponseDto _loginResponse;

        public frmLogin()
        {
            InitializeComponent();
            _authServices = new AuthServces();
        }

        /// <summary>
        /// تنفيذ عملية تسجيل الدخول بعد التحقق من صحة المدخلات
        /// </summary>
        private async Task LoginAsync()
        {
            error.Clear();

            string email = txtemail.Text.Trim();
            string password = txtpassword.Text;

            // 1️⃣ التحقق من المدخلات
            if (AuthServces.HasEmptyValues(email) || !AuthServces.IsValidEmail(email))
            {
                error.SetError(txtemail, "يرجى إدخال بريد إلكتروني صحيح");
                return;
            }

            if (AuthServces.HasEmptyValues(password))
            {
                error.SetError(txtpassword, "يرجى إدخال كلمة المرور");
                return;
            }

            // 2️⃣ تجهيز بيانات الدخول
            var loginDto = new LoginDto
            {
                Email = email,
                Password = password
            };

            try
            {
                ToggleLoginButton(false);

                // 3️⃣ استدعاء الخدمة
                _loginResponse = await _authServices.LoginAsync(loginDto);

                // 4️⃣ التحقق من النتيجة
                if (_loginResponse == null)
                {
                    MessageBox.Show(
                        "بيانات الدخول غير صحيحة",
                        "فشل تسجيل الدخول",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // 5️⃣ فتح النظام
                using var mainForm = new FrmMainSystem(_loginResponse);
                Hide();
                mainForm.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ غير متوقع: {ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                ToggleLoginButton(true);
            }
        }

        /// <summary>
        /// تمكين / تعطيل زر تسجيل الدخول
        /// </summary>
        private void ToggleLoginButton(bool enabled)
        {
            LogIn.Enabled = enabled;
            Cursor = enabled ? Cursors.Default : Cursors.WaitCursor;
        }

        /// <summary>
        /// حدث زر تسجيل الدخول
        /// </summary>
        private async void LogIn_Click(object sender, EventArgs e)
        {
            await LoginAsync();
        }

        /// <summary>
        /// فتح شاشة تعديل كلمة المرور
        /// </summary>
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var form = new frmUpdateMyPassword();
            form.ShowDialog();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmAddNewUsers frmAdd = new FrmAddNewUsers("adsds");
            frmAdd.ShowDialog();
        }
    }
}
