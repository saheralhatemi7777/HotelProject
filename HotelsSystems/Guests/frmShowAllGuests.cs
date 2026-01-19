using Service_Layer.Dtos.GuestDto;
using Service_Layer.Servces.GuestServces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Guests
{
    public partial class frmShowAllGuests : Form
    {
        #region Fields

        private readonly GuestServces _guestServices;
        private readonly Guid _UserId;

        #endregion

        #region Constructor

        public frmShowAllGuests(Guid UserId)
        {
            InitializeComponent();

            _UserId = UserId;
            _guestServices = new GuestServces();
        }

        #endregion

        #region Form Events

        private async void frmShowAllGuests_Load(object sender, EventArgs e)
        {
            InitializeSearchOptions();
            await LoadGuestsAsync();
            ConfigureGrid();
        }

        private async void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            await SearchAsync();
        }

        #endregion

        #region Core Logic

        /// <summary>
        /// Loads all guests without filters.
        /// </summary>
        private async Task LoadGuestsAsync()
        {
            var filter = new FilterGuetsDto();
            var guests = await _guestServices.GetAllGuestServces(filter);

            dataGridView1.DataSource = _guestServices.ToDataTable(guests);
        }

        /// <summary>
        /// Executes search based on selected filter type.
        /// </summary>
        private async Task SearchAsync()
        {
            try
            {
                var filter = BuildFilterFromUI();

                var guests = await _guestServices.GetAllGuestServces(filter);
                dataGridView1.DataSource = _guestServices.ToDataTable(guests);

                ConfigureGrid();
            }
            catch
            {
                // Intentionally silent (typing errors / incomplete input)
            }
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Builds filter DTO based on UI selection.
        /// </summary>
        private FilterGuetsDto BuildFilterFromUI()
        {
            var filter = new FilterGuetsDto();
            var searchText = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
                return filter;

            switch (comboBox1.SelectedItem?.ToString())
            {
                case "اسم النزيل":
                    filter.Name = searchText;
                    break;

                case "رقم الهوية":
                    if (int.TryParse(searchText, out int idNumber))
                        filter.IdentificationNumber = idNumber;
                    break;

                case "رقم الهاتف":
                    filter.PhoneNumber = searchText;
                    break;

                case "اسم المشرف":
                    filter.EmployeeName = searchText;
                    break;
            }

            return filter;
        }

        /// <summary>
        /// Configures DataGridView appearance and behavior.
        /// </summary>
        private void ConfigureGrid()
        {
            if (dataGridView1.Columns.Count == 0)
                return;

            dataGridView1.Columns["GuestsId"].Visible = false;

            dataGridView1.Columns[1].HeaderText = "اسم النزيل";
            dataGridView1.Columns[2].HeaderText = "الإيميل";
            dataGridView1.Columns[3].HeaderText = "رقم الهاتف";
            dataGridView1.Columns[4].HeaderText = "العنوان";
            dataGridView1.Columns[5].HeaderText = "الجنس";
            dataGridView1.Columns[6].HeaderText = "عدد الأشخاص";
            dataGridView1.Columns[7].HeaderText = "رقم هوية النزيل";
            dataGridView1.Columns[8].HeaderText = "نوع الهوية";
            dataGridView1.Columns[9].HeaderText = "اسم المشرف";

            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 200;
            dataGridView1.Columns[4].Width = 200;
            dataGridView1.Columns[5].Width = 100;
            dataGridView1.Columns[6].Width = 150;
            dataGridView1.Columns[7].Width = 150;
            dataGridView1.Columns[8].Width = 150;
            dataGridView1.Columns[9].Width = 150;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        /// <summary>
        /// Initializes search combo box.
        /// </summary>
        private void InitializeSearchOptions()
        {
            comboBox1.SelectedIndex = 0;
        }

        /// <summary>
        /// Returns selected guest Id or null.
        /// </summary>
        private Guid? GetSelectedGuestId()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            return Guid.Parse(dataGridView1.CurrentRow.Cells["GuestsId"].Value.ToString());
        }

        #endregion

        #region Actions

        private void button1_Click(object sender, EventArgs e)
        {
            OpenGuestForm();
        }

        private void تعديلبياناتالنزيلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var guestId = GetSelectedGuestId();
            if (guestId == null)
                return;

            OpenGuestForm(guestId);
        }

        private void اضافةنزلاءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenGuestForm();
        }

        /// <summary>
        /// Opens Add / Update Guest form.
        /// </summary>
        private void OpenGuestForm(Guid? guestId = null)
        {
            var form = new frmAddUpdateGuests(_UserId, guestId);
            form.OnCompleted = async () => await LoadGuestsAsync();
            form.ShowDialog();
        }

        #endregion


     
        
    }
}
