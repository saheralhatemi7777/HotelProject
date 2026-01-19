using Hotel.ServiceLayer.Dtos.BookingDto.FilteringDto;
using Service_Layer.Dtos.Auth;
using Service_Layer.Dtos.BookingDto;
using Service_Layer.Servces.BookingServces;
using Service_Layer.Servces.Roomservces;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Booking
{
    public partial class frmShowAllBookingCanceled : Form
    {
        #region Fields

        // Services layer dependencies
        private readonly BookingServces _bookingServices;
        private readonly RoomServces _roomServices;

        // Logged-in user context
        private readonly LoginResponseDto _login;

        // Currently selected booking (if needed later)
        private int BookingId;

        #endregion

        #region Constructor

        public frmShowAllBookingCanceled(LoginResponseDto login)
        {
            _login = login ?? throw new ArgumentNullException(nameof(login));

            InitializeComponent();

            // Services initialization
            _bookingServices = new BookingServces(_login.Token);
            _roomServices = new RoomServces();
        }

        #endregion

        #region Load & Initialization

        private async void frmShowAllBookingCanceled_Load(object sender, EventArgs e)
        {
            // Initial load of canceled bookings
            await  LoadCanceledBookings();
        }

        #endregion

        #region Data Loading & Grid Configuration

        /// <summary>
        /// Loads all canceled bookings and prepares the DataGridView.
        /// </summary>
        public async void SettingGridView()
        {
            await LoadCanceledBookings();
        }

        private async Task LoadCanceledBookings()
        {
            try
            {
                var filter = new FilteringBookingDataDto();
                var bookings = await _bookingServices.GetAllBookings(filter);

                if (bookings == null || bookings.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للعرض");
                    return;
                }

                // Only canceled bookings are displayed
                dataGridView1.DataSource =
                    _bookingServices.ToDataTable(bookings, "تم تعطيل الحجز");

                ConfigureGrid();
                comboBox1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب البيانات:\n" + ex.Message);
            }
        }

        /// <summary>
        /// Centralized DataGridView configuration.
        /// Keeps UI logic in one place.
        /// </summary>
        private void ConfigureGrid()
        {
            if (dataGridView1.Columns.Count == 0)
                return;

            // Visibility
            dataGridView1.Columns[0].Visible = true;   // BookingId
            dataGridView1.Columns[1].Visible = false;  // RoomId

            // Headers (Arabic UI labels)
            dataGridView1.Columns[0].HeaderText = "رقم الحجز";
            dataGridView1.Columns[2].HeaderText = "رقم الغرفة";
            dataGridView1.Columns[3].HeaderText = "اسم النزيل";
            dataGridView1.Columns[4].HeaderText = "تاريخ الحجز";
            dataGridView1.Columns[5].HeaderText = "تاريخ الدخول";
            dataGridView1.Columns[6].HeaderText = "تاريخ الخروج";
            dataGridView1.Columns[7].HeaderText = "الحالة";
            dataGridView1.Columns[8].HeaderText = "باقي المبلغ";
            dataGridView1.Columns[9].HeaderText = "حالة الدفع";
            dataGridView1.Columns[10].HeaderText = "طريقة الدفع";
            dataGridView1.Columns[11].HeaderText = "مدة الإقامة";
            dataGridView1.Columns[12].HeaderText = "الوصف";
            dataGridView1.Columns[13].HeaderText = "الموظف";

            // Column widths
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 70;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 150;
            dataGridView1.Columns[4].Width = 150;
            dataGridView1.Columns[5].Width = 150;
            dataGridView1.Columns[6].Width = 100;
            dataGridView1.Columns[7].Width = 150;
            dataGridView1.Columns[8].Width = 100;
            dataGridView1.Columns[9].Width = 100;
            dataGridView1.Columns[10].Width = 100;
            dataGridView1.Columns[11].Width = 100;
            dataGridView1.Columns[12].Width = 150;

            // UX best practices
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        #endregion

        #region Search Logic

        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var filter = BuildFilterFromUI();
                var bookings = await _bookingServices.GetAllBookings(filter);

                dataGridView1.DataSource =
                    _bookingServices.ToDataTable(bookings, "تم تعطيل الحجز");

                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message);
            }
        }

        /// <summary>
        /// Builds filtering DTO based on current UI state.
        /// Isolated for clarity and reuse.
        /// </summary>
        private FilteringBookingDataDto BuildFilterFromUI()
        {
            var filter = new FilteringBookingDataDto();
            var searchText = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
                return filter;

            switch (comboBox1.SelectedItem?.ToString())
            {
                case "رقم الغرفة":
                    if (int.TryParse(searchText, out int room))
                        filter.RoomNumber = room;
                    break;

                case "اسم العميل":
                    filter.GuestName = searchText;
                    break;

                case "تاريخ الدخول":
                    if (DateTime.TryParse(searchText, out DateTime inDate))
                        filter.CheckInDate = inDate;
                    break;

                case "تاريخ الخروج":
                    if (DateTime.TryParse(searchText, out DateTime outDate))
                        filter.CheckOutDate = outDate;
                    break;
            }

            return filter;
        }

        #endregion

        #region Actions

        private void عرضتفاصيلالحجزToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int bookingId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            // Open details form in read-only context
            var frm = new frmShowBookingDetils(_login.Token, bookingId);
            frm.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Unused Events

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Intentionally left empty
        }

        #endregion
    }
}
