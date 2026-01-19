using Service_Layer.Dtos.Auth;
using Service_Layer.Servces.AuthServeces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Auth
{
    public partial class frmUpdateMyPassword : Form
    {
        #region Constructor
        private readonly AuthServces _authServices;

        public frmUpdateMyPassword()
        {
            InitializeComponent();
            _authServices = new AuthServces();
        }

#endregion

        #region Function

        /// <summary>
        /// تحديث كلمة مرور المستخدم بعد التحقق من صحة المدخلات
        /// </summary>
        private async Task UpdatePasswordAsync()
        {
            // قراءة القيم مع إزالة المسافات
            string email = txtemail.Text.Trim();
            string newPassword = txtpasswordNew.Text.Trim();
            string confirmPassword = txtChingpassword.Text.Trim();

            // 1️⃣ التحقق من المدخلات
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("يرجى إدخال البريد الإلكتروني", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("يرجى إدخال كلمة المرور الجديدة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("كلمتا المرور غير متطابقتين", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2️⃣ تجهيز الطلب
            var request = new RequestEditUserPassword
            {
                Email = email,
                Password = newPassword
            };

            try
            {
                // 3️⃣ استدعاء الخدمة
                bool isUpdated = await _authServices.EditPasswordAsync(request);

                // 4️⃣ معالجة النتيجة
                if (isUpdated)
                {
                    MessageBox.Show(
                        "تم تعديل كلمة المرور بنجاح",
                        "نجاح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "فشل تعديل كلمة المرور، تأكد من صحة البريد الإلكتروني",
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // 5️⃣ معالجة أي خطأ غير متوقع
                MessageBox.Show(
                    $"حدث خطأ غير متوقع: {ex.Message}",
                    "استثناء",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        #endregion


        #region Events

        /// <summary>
        /// حدث زر التحديث
        /// </summary>
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            btnUpdate.Enabled = false; // منع الضغط المتكرر
            await UpdatePasswordAsync();
            btnUpdate.Enabled = true;
        }

        #endregion

    }
}
