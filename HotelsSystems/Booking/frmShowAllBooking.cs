using Hotel.ServiceLayer.Dtos.BookingDto.FilteringDto;
using Service_Layer.Dtos.Auth;
using Service_Layer.Dtos.BookingDto;
using Service_Layer.Servces.BookingServces;
using Service_Layer.Servces.Roomservces;
using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Booking
{
    public partial class frmShowAllBooking : Form
    {
        #region Fields

        private readonly BookingServces _bookingServices;
        private readonly RoomServces _roomServices;
        private readonly LoginResponseDto _login;

        private int BookingId;

        #endregion

        #region Constructor

        public frmShowAllBooking(LoginResponseDto login)
        {
            _login = login;
            InitializeComponent();

            _bookingServices = new BookingServces(_login.Token);
            _roomServices = new RoomServces();
        }

        #endregion

        #region Load & Initialization

        public void frmShowAllBooking_Load()
        {
            // ربط الحدث ديناميكيًا
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;

            LoadBookings();
        }

        private async void frmShowAllBooking_Load(object sender, EventArgs e)
        {
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            comboBox1.SelectedIndex = 0;

            await LoadBookings();
        }

        #endregion

        #region Data Loading

        /// <summary>
        /// تحميل جميع الحجوزات وضبط الـ Grid
        /// </summary>
        private async Task LoadBookings()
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

                dataGridView1.DataSource = _bookingServices.ToDataTable(bookings, "فعال");
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب البيانات:\n" + ex.Message);
            }
        }

        /// <summary>
        /// إعداد الأعمدة (عناوين – أحجام – إخفاء)
        /// </summary>
        private void ConfigureGrid()
        {
            if (dataGridView1.Columns.Count == 0)
                return;

            dataGridView1.Columns["BookingId"].Visible = true;
            dataGridView1.Columns["RoomId"].Visible = false;

            dataGridView1.Columns[2].HeaderText = "رقم الغرفة";
            dataGridView1.Columns[3].HeaderText = "اسم النزيل";
            dataGridView1.Columns[4].HeaderText = "تاريخ الحجز";
            dataGridView1.Columns[5].HeaderText = "تاريخ الدخول";
            dataGridView1.Columns[6].HeaderText = "تاريخ الخروج";
            dataGridView1.Columns[7].HeaderText = "الحالة";
            dataGridView1.Columns[8].HeaderText = "سعر المكان";
            dataGridView1.Columns[9].HeaderText = "باقي المبلغ";
            dataGridView1.Columns[10].HeaderText = "حالة الدفع";
            dataGridView1.Columns[11].HeaderText = "طريقة الدفع";
            dataGridView1.Columns[12].HeaderText = "مدة الإقامة";
            dataGridView1.Columns[13].HeaderText = "الوصف";
            dataGridView1.Columns[14].HeaderText = "الموظف";

            dataGridView1.Columns[0].Width = 10;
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

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        #endregion

        #region Grid Alerts Logic

        // تنبيهات تلقائية عند اقتراب موعد الخروج
        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!DateTime.TryParse(row.Cells["CheckOutDate"].Value?.ToString(), out DateTime checkOut))
                    continue;

                var hoursLeft = (checkOut - DateTime.Now).TotalHours;

                if (hoursLeft <= 0)
                {
                    SetRowStyle(row, Color.Red, Color.White);
                }
                else if (hoursLeft <= 6)
                {
                    SetRowStyle(row, Color.Yellow, Color.Black);
                }
                else
                {
                    SetRowStyle(row, Color.White, Color.Black);
                }
            }
        }

        private void SetRowStyle(DataGridViewRow row, Color backColor, Color foreColor)
        {
            row.DefaultCellStyle.BackColor = backColor;
            row.DefaultCellStyle.ForeColor = foreColor;
        }

        #endregion

        #region Actions

        private async void تعطيلالحجزToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int bookingId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            Guid roomId = Guid.Parse(dataGridView1.CurrentRow.Cells[1].Value.ToString());

            if (bookingId == 0)
            {
                MessageBox.Show("حدث خطأ، تحقق من البيانات.");
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من تعطيل هذا الحجز؟",
                "تأكيد",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var update = new UpdateBookingStatusDto
            {
                BokingId = bookingId,
                Status = "تم تعطيل الحجز"
            };

            await _bookingServices.UpdateBookingstatus(update);
            await _roomServices.UpdateStatus(roomId, "فارغ");

            await LoadBookings();
        }

        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var filter = BuildFilterFromUI();
                var bookings = await _bookingServices.GetAllBookings(filter);

                dataGridView1.DataSource = _bookingServices.ToDataTable(bookings, "فعال");
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message);
            }
        }

        private FilteringBookingDataDto BuildFilterFromUI()
        {
            var filter = new FilteringBookingDataDto();
            string value = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
                return filter;

            switch (comboBox1.SelectedItem?.ToString())
            {
                case "رقم الغرفة":
                    if (int.TryParse(value, out int room))
                        filter.RoomNumber = room;
                    break;

                case "اسم العميل":
                    filter.GuestName = value;
                    break;

                case "تاريخ الدخول":
                    if (DateTime.TryParse(value, out DateTime inDate))
                        filter.CheckInDate = inDate;
                    break;

                case "تاريخ الخروج":
                    if (DateTime.TryParse(value, out DateTime outDate))
                        filter.CheckOutDate = outDate;
                    break;
            }

            return filter;
        }

        private void عرضتفاصيلالحجزToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            int bookingId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            var frm = new frmShowBookingDetils(_login.Token, bookingId);
            frm.ShowDialog();
        }


        private async void اخراجفاتورةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            // جلب البيانات من الخدمة
            var stockData = await _bookingServices.GetBookingsDetilsById(Id);

            // تحويل إلى DataTable
            DataTable dt = _bookingServices.ToDataTable(stockData);

            // مسار مؤقت
            string tempPath = Path.Combine(Path.GetTempPath(), "StockReport.pdf");

            // توليد PDF
            _bookingServices.GeneratePdfFromDataTable(dt, tempPath, "تقرير  حركة المخزون");

            // فتح PDF في المتصفح الافتراضي
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = tempPath,
                UseShellExecute = true
            });
        }
       #endregion
}
}
