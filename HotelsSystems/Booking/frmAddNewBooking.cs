using HotelsSystems.Guests;
using Service_Layer.Dtos.BookingDto;
using Service_Layer.Servces.BookingServces;
using Service_Layer.Servces.GuestServces;
using Service_Layer.Servces.Roomservces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Booking
{
    public partial class frmAddNewBooking : Form
    {
        #region Fields

        private readonly GuestServces _guestServices;
        private readonly BookingServces _bookingServices;
        private readonly RoomServces _roomServices;

        private Guid _guestId;
        private readonly Guid _userId;
        private readonly Guid _roomId;
        private readonly string _token;

        public Action dlgt;

        #endregion

        #region Constructor

        public frmAddNewBooking(string Tokin, Guid RoomId, Guid UserId)
        {
            InitializeComponent();

            _token = Tokin;
            _roomId = RoomId;
            _userId = UserId;

            _guestServices = new GuestServces();
            _bookingServices = new BookingServces(_token);
            _roomServices = new RoomServces();
        }

        #endregion

        #region Core Logic

        /// <summary>
        /// Adds new booking after validation.
        /// </summary>
        public async void AddNewBooking()
        {
            try
            {
                ValidateBookingForm();

                var bookingDto = BuildBookingDto();

                var result = await _bookingServices.AddNewBookingServces(bookingDto);
                if (result == -1)
                    throw new Exception("حدث خطأ أثناء إضافة الحجز.");

                await _roomServices.UpdateStatus(_roomId, "محجوز");

                MessageBox.Show("تم إضافة الحجز بنجاح");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Retrieves guest details by name.
        /// </summary>
        public async void GetUserDetilsByName(string GName)
        {
            if (string.IsNullOrWhiteSpace(GName))
            {
                MessageBox.Show("يرجى إدخال اسم النزيل.");
                return;
            }

            var guest = await _guestServices.GetGuestDetilServcesByName(GName);

            if (guest == null)
            {
                MessageBox.Show("لا توجد بيانات لهذا النزيل.");
                return;
            }

            txtusername.Text = guest.Name ?? "لا يوجد بيانات";
            txtaddres.Text = guest.Address ?? "لا يوجد بيانات";
            txtphonenumber.Text = guest.PhoneNumber ?? "لا يوجد بيانات";

            _guestId = guest.GuestsId;
        }

        #endregion

        #region Helpers
        /// <summary>
        /// Vlidtion Controller
        /// </summary>
        /// <exception cref="Exception"></exception>
        private void ValidateBookingForm()
        {
            if (_bookingServices.NotFoundData(txtDescription.Text, txtStayDuration.Text))
                throw new Exception("تحقق من صحة واكتمال البيانات.");

            if (_guestId == Guid.Empty)
                throw new Exception("يرجى اختيار نزيل قبل إتمام الحجز.");

            if (comPaymentStatus.Text == "باقي" && string.IsNullOrWhiteSpace(txtbalanse.Text))
                throw new Exception("يرجى إدخال المبلغ المتبقي.");
        }


        /// <summary>
        /// Take Data From Controller Function
        /// </summary>
        /// <returns></returns>
        private CreateBookingDtos BuildBookingDto()
        {
            return new CreateBookingDtos
            {
                RoomId = _roomId,
                GuestId = _guestId,
                UserId = _userId,
                Description = string.IsNullOrWhiteSpace(txtDescription.Text)
                                ? "لا يوجد ملاحظات"
                                : txtDescription.Text,
                Status = comStatus.Text,
                StayDuration = int.Parse(txtStayDuration.Text),
                PaymentStatus = comPaymentStatus.Text,
                PaymentMethod = comPaymentMethod.Text,
                CheckInDate = CheckInDate.Value,
                CheckOutDate = CheckOutDate.Value,
                BookingDate = DateTime.UtcNow,
                balance = string.IsNullOrWhiteSpace(txtbalanse.Text)
                            ? 0
                            : int.Parse(txtbalanse.Text)
            };
        }

        #endregion

        #region Events (DO NOT RENAME)

        private void frmAddNewBooking_Load(object sender, EventArgs e)
        {
            comPaymentMethod.SelectedIndex = 0;
            comPaymentStatus.SelectedIndex = 0;
            comStatus.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnsearsh_Click(object sender, EventArgs e)
        {
            GetUserDetilsByName(txtsearsh.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من تأكيد هذه العملية؟",
                "تأكيد",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AddNewBooking();
                dlgt?.Invoke();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasRemaining = comPaymentStatus.Text == "باقي";
            labRemaining.Visible = hasRemaining;
            txtbalanse.Visible = hasRemaining;
        }

        private void txtRemaining_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtStayDuration_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowAllGuests frm = new frmShowAllGuests(Guid.NewGuid());
            frm.ShowDialog();
        }

    
        #endregion
    }
}
