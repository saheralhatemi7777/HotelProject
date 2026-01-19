using Service_Layer.Dtos.UserDto;
using Service_Layer.Servces.UserServsecs;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Users
{
    public partial class frmUpdateUser : Form
    {
        private readonly UsersServces _services;
        private readonly Guid _userId;
        private string _token;

        // Delegate لإشعار النماذج الأخرى عند تعديل بيانات المستخدم
        public delegate void Delegation();
        public Delegation dlgt;

        public frmUpdateUser(string Token, Guid Id)
        {
            InitializeComponent();
            _token = Token;
            _userId = Id;

            // تهيئة خدمة المستخدمين
            _services = new UsersServces(_token);
        }

        #region Data Loading and Binding

        /// <summary>
        /// تحميل بيانات المستخدم من الخدمة وربطها بالواجهة
        /// </summary>
        public async Task GetData()
        {
            var user = await _services.GetUserDetilServces(_userId);
            if (user == null)
            {
                MessageBox.Show("تعذر جلب بيانات المستخدم", "Error");
                Close();
                return;
            }

            TxtName.Text = user.Name;
            TxtLastName.Text = user.LastName;
            txtemail.Text = user.Email;
            TxtAddres.Text = user.Address;
            TxtPhoneNumber.Text = user.Phone;
            piImage.ImageLocation = user.UserImage;

            // تعيين نوع الحساب حسب الدور
            if (user.Role == "Admin")
                Admin.Checked = true;
            else
                Users.Checked = true;
        }

        #endregion

        #region DTO Builder

        /// <summary>
        /// بناء DTO من البيانات الموجودة في الواجهة
        /// </summary>
        /// <returns>DTO جاهز للإرسال للخدمة</returns>
        /// <summary>
        /// بناء DTO للمستخدم الجديد أو تحديث البيانات
        /// </summary>
        /// <returns>DTO جاهز للإرسال للخدمة، أو null إذا كان هناك خطأ بالبيانات</returns>
        private UpdateUserDto BuildUserDto()
        {
            // التحقق من صحة البريد الإلكتروني قبل إنشاء DTO
            if (!_services.IsValidEmail(txtemail.Text))
            {
                errorProvider1.SetError(txtemail, "صيغة ايميل غير صحيحة");
                return null;
            }

            // بناء الكائن
            var dto = new UpdateUserDto
            {
                Name = TxtName.Text.Trim(),
                LastName = TxtLastName.Text.Trim(),
                Email = txtemail.Text.Trim(),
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

        #endregion

        #region Save User

        /// <summary>
        /// حفظ تعديل بيانات المستخدم
        /// </summary>
        public async Task SaveData()
        {
            var dto = BuildUserDto();
            if (dto == null) return; // البريد غير صالح

            bool result = await _services.UpdateUserServces(_userId, dto);
            if (result)
            {
                MessageBox.Show("تم تعديل البيانات بنجاح", "Success");
                dlgt?.Invoke(); // إشعار النماذج الأخرى
                Close();
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء تعديل البيانات", "Error");
            }
        }

        #endregion

        #region Events

        private async void button2_Click(object sender, EventArgs e)
        {
            await SaveData();
        }

        private async void frmUpdateUser_Load(object sender, EventArgs e)
        {
            await GetData();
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

        private void Employee_CheckedChanged(object sender, EventArgs e)
        {
            // إظهار مجموعة بيانات الموظف فقط إذا تم اختيار Employee
            groupEmployee.Visible = Employee.Checked;
        }

        #endregion
    }
}
