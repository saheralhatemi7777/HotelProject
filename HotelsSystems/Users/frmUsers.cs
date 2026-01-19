using HotelsSystems;
using HotelsSystems.Users;
using Service_Layer.Servces.UserServsecs;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Service_Layer.Dtos.UserDto.UsareDto;

namespace HotelsSystem.Users
{
    public partial class frmUsers : Form
    {
        private readonly UsersServces _services;
        private readonly string _token;

        public frmUsers(string Token)
        {
            InitializeComponent();
            _token = Token;
            _services = new UsersServces(_token); // تهيئة الخدمة
        }

        #region Load Data

        /// <summary>
        /// تحميل بيانات المستخدمين وعرضها في DataGridView
        /// </summary>
        public async void frmUsers_Load()
        {
            await LoadUsersAsync();
        }

        private async void frmUsers_Load(object sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        /// <summary>
        /// جلب البيانات من API وتحويلها لجدول وعرضها
        /// </summary>
        private async Task LoadUsersAsync()
        {
            try
            {
                var filter = new UsersDataDto();
                var usersList = await _services.GetUsersAsync(filter);
                var table = _services.ToDataTable(usersList);
                dataGridView1.DataSource = table;

                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب البيانات: " + ex.Message);
            }
        }

        /// <summary>
        /// تنسيق الأعمدة وأبعادها
        /// </summary>
        private void FormatDataGridView()
        {
            if (dataGridView1.Columns.Count == 0) return;

            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[1].Width = 300;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 200;
            dataGridView1.Columns[4].Width = 200;
            dataGridView1.Columns[5].Width = 200;

            comboBox2.SelectedIndex = 0;
        }

        #endregion

        #region CRUD Actions

        private void اضافةمستخدمجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenAddUserForm();
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            OpenAddUserForm();
        }

        private void OpenAddUserForm()
        {
            var usersForm = new FrmAddNewUsers(_token);
            usersForm.delget = frmUsers_Load; // تحديث الجدول بعد إضافة مستخدم
            usersForm.ShowDialog();
        }

        private void تعديلبياناتالمستخدمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            Guid userId = Guid.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            var updateForm = new frmUpdateUser(_token, userId);
            updateForm.dlgt = frmUsers_Load; // تحديث الجدول بعد التعديل
            updateForm.ShowDialog();
        }

        private async void حذفبياناتالمستخدمToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            if (MessageBox.Show("هل انت متاكد من حذف بيانات هذ المستخدم", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Guid userId = Guid.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                var result = await _services.DeleteUserServces(userId);
                await LoadUsersAsync();
            }
        }

        private void عرضالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            Guid userId = Guid.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            var detailsForm = new frmShowUserDetils(_token, userId);
            detailsForm.ShowDialog();
        }

        #endregion

        #region Search / Filter

        private async void txtsearsh_TextChanged(object sender, EventArgs e)
        {
            await FilterUsersAsync();
        }

        /// <summary>
        /// فلترة البيانات حسب النص المختار في TextBox و ComboBox
        /// </summary>
        private async Task FilterUsersAsync()
        {
            try
            {
                string searchText = txtsearsh.Text.Trim();
                if (string.IsNullOrEmpty(searchText)) return;

                var filter = new UsersDataDto();

                switch (comboBox2.SelectedItem.ToString())
                {
                    case "الاسم":
                        filter.Name = searchText;
                        break;
                    case "اللقب":
                        filter.LastName = searchText;
                        break;
                    case "الهاتف":
                        filter.Phone = searchText;
                        break;
                    case "العنوان":
                        filter.Address = searchText;
                        break;
                }

                var usersList = await _services.GetUsersAsync(filter);
                dataGridView1.DataSource = _services.ToDataTable(usersList);
                FormatDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message);
            }
        }

        #endregion
    }
}
