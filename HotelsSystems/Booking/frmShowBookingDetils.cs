using Service_Layer.Servces.BookingServces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Booking
{
    public partial class frmShowBookingDetils : Form
    {
        #region Fields

        private BookingServces _Servces;
        private int _BookingId = 0;
        private string _Token;

        #endregion

        #region Constructor

        public frmShowBookingDetils(string Token, int BookingId)
        {
            InitializeComponent();

            _Token = Token;
            _BookingId = BookingId;

            _Servces = new BookingServces(_Token);
        }

        #endregion

        #region Functions

        /// <summary>
        /// جلب تفاصيل الحجز وعرضها في الواجهة
        /// </summary>
        public async Task GetBoookingDetils()
        {
            try
            {
                var book = await _Servces.GetBookingsDetilsById(_BookingId);

                if (book is null)
                {
                    MessageBox.Show(
                        "لم يتم العثور على بيانات الحجز",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                labroonumber.Text = book.RoomNumber.ToString();
                labguetsName.Text = book.GuestName;
                labemmployee.Text = book.UserName;
                labmdi.Text = book.StayDuration.ToString();
                labbalanse.Text = book.balance.ToString();
                labbookingstatus.Text = book.Status;
                labchckindate.Text = book.CheckInDate.ToString();
                labcheckoutdate.Text = book.CheckOutDate.ToString();
                labdescreption.Text = book.Description;
                labcreatebooking.Text = book.BookingDate.ToString();
                labdfstatus.Text = book.PaymentStatus;
                labcach.Text = book.PaymentMethod;
                labtotal.Text = Convert.ToString(book.Price * book.StayDuration);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء جلب تفاصيل الحجز: {ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Events

        private async void frmShowBookingDetils_Load(object sender, EventArgs e)
        {
            await GetBoookingDetils();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
