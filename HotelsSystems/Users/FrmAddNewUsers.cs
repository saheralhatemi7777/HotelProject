using Microsoft.VisualBasic.ApplicationServices;
using Service_Layer.Dtos.UserDto;
using Service_Layer.Servces.UserServsecs;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Users
{
    public partial class FrmAddNewUsers : Form
    {
        private readonly UsersServces _services;
        private string _token;

        // Delegate لإشعار النماذج الأخرى عند إضافة مستخدم جديد
        public delegate void LocalDelget();
        public LocalDelget delget;

        public FrmAddNewUsers(string Token)
        {
            InitializeComponent();
            _token = Token;

            // تهيئة الخدمة قبل أي استخدام
            _services = new UsersServces(_token);
        }

        /// <summary>
        /// يجمع بيانات النموذج ويبني DTO للمستخدم الجديد
        /// </summary>
        /// <returns>DTO جاهز للإرسال للخدمة</returns>
        /// <summary>
        /// بناء DTO للمستخدم الجديد أو تحديث البيانات
        /// </summary>
        /// <returns>DTO جاهز للإرسال للخدمة، أو null إذا كان هناك خطأ بالبيانات</returns>
        private AddNewUserDto BuildUserDto()
        {
            // التحقق من صحة البريد الإلكتروني قبل إنشاء DTO
            if (!_services.IsValidEmail(txtemail.Text))
            {
                errorProvider1.SetError(txtemail, "صيغة ايميل غير صحيحة");
                return null;
            }

            // بناء الكائن
            var dto = new AddNewUserDto
            {
                Name = TxtName.Text.Trim(),
                LastName = TxtLastName.Text.Trim(),
                Email = txtemail.Text.Trim(),
                Password = txtpassword.Text.Trim(),
                Address = TxtAddres.Text.Trim(),
                Phone = TxtPhoneNumber.Text.Trim(),
                Salary = int.TryParse(txtsalary.Text, out int salary) ? salary : 0,
                Department = comDepartments.Text.Trim() ?? "Null",
                UserImage = piImage.ImageLocation ?? "Not/Found/Image"
            };

            // تحديد الصلاحية حسب الاختيار
            // 0 = Admin, 1 = User عادي, 2 = Employee
            if (Admin.Checked)
                dto.RoleId = 0;
            else if (Employee.Checked)
                dto.RoleId = 2;
            else
                dto.RoleId = 1;

            return dto;
        }

        /// <summary>
        /// إضافة مستخدم جديد للنظام
        /// </summary>
        public async Task AddUser()
        {
            // تحقق من اكتمال البيانات في النموذج
            if (_services.NotFoundData(TxtName.Text, TxtLastName.Text, TxtPhoneNumber.Text, TxtAddres.Text))
            {
                MessageBox.Show("تحقق من اكتمال البيانات", "Error");
                return;
            }

            var dto = BuildUserDto();
            if (dto == null) return; // البريد غير صالح

            // إرسال البيانات إلى الخدمة
            bool result = await _services.AddNewUserServices(dto);
            if (result)
            {
                MessageBox.Show("تم إضافة المستخدم بنجاح", "Success");
                Close();
            }
            else
            {
                MessageBox.Show($"حدث خطأ أثناء إضافة المستخدم تحقق من صحة البيانات او ان موجود مستخدم باسم هذ", "Error");
            }
        }

        #region Events

        private void button1_Click(object sender, EventArgs e)
        {
            // إغلاق النموذج
            Close();
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            // حفظ البيانات واستدعاء delegate لتحديث النماذج الأخرى
            await AddUser();
            delget?.Invoke();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // اختيار صورة للمستخدم
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "اختر صورة"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                piImage.ImageLocation = openFileDialog.FileName;
            }
        }

        private void TxtPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        //=======
        private void Employee_CheckedChanged_1(object sender, EventArgs e)
        {
            // التحكم في ظهور مجموعة بيانات الموظف بناءً على نوع الحساب
            groupEmployee.Visible = Employee.Checked;
        }

        #endregion

        
    }
}
