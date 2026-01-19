using Service_Layer.Servces.UserServsecs;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Users
{
    public partial class frmShowUserDetils : Form
    {
        // =========================
        // Dependencies
        // =========================
        private readonly UsersServces _services;

        // =========================
        // State
        // =========================
        private readonly Guid _userId;
        private readonly string _token;

        // =========================
        // Constructor
        // =========================
        public frmShowUserDetils(string token, Guid userId)
        {
            InitializeComponent();

            _token = token;
            _userId = userId;

            // تهيئة الخدمة مع التوكن
            _services = new UsersServces(_token);
        }

        // =========================
        // Load User Details
        // =========================
        private async Task LoadUserDetailsAsync()
        {
            var user = await _services.GetUserDetilServces(_userId);

            if (user == null)
            {
                MessageBox.Show("لم يتم العثور على بيانات المستخدم");
                return;
            }

            // ===== Reset role checkboxes =====
            Admin.Checked = false;
            Users.Checked = false;
            Employee.Checked = false;

            // ===== تحديد الصلاحية =====
            switch (user.Role)
            {
                case "Admin":
                    Admin.Checked = true;
                    break;

                case "User":
                    Users.Checked = true;
                    break;

                case "Employee":
                    Employee.Checked = true;
                    break;

                default:
                    MessageBox.Show("صلاحية المستخدم غير معروفة");
                    break;
            }

            // ===== Basic Info =====
            txtusername.Text = user.Name ?? string.Empty;
            txtlastname.Text = user.LastName ?? string.Empty;
            txtaddres.Text = user.Address ?? string.Empty;
            txtphonenumber.Text = user.Phone ?? string.Empty;

            // ===== Image =====
            picimgae.ImageLocation = string.IsNullOrWhiteSpace(user.UserImage)
                ? null
                : user.UserImage;

            // ===== Employee Optional Info =====
            labSalary.Text = user.Salary > 0
                ? user.Salary.ToString()
                : "لا يوجد";

            labDepartment.Text = string.IsNullOrWhiteSpace(user.Department)
                ? "لا يوجد"
                : user.Department;
        }

        // =========================
        // Events
        // =========================
        private async void frmShowUserDetils_Load(object sender, EventArgs e)
        {
            await LoadUserDetailsAsync();
        }

        // =========================
        // Events Closeed
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
