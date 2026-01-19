using HotelsSystems.Auth;
using HotelsSystems.Booking;
using Service_Layer.Dtos.Auth;
using Service_Layer.Servces.UserServsecs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace HotelsSystem
{
    public partial class frmMainScreen : Form
    {
        private readonly UsersServces _Servces;
        private readonly IHttpClientFactory _httpClient;

        private LoginResponseDto _dto;
        public frmMainScreen(LoginResponseDto login)
        {
            InitializeComponent();
            _dto = login;
        }

        #region Events

        /// <summary>
        /// حدث تحميل الفورم
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void frmMainScreen_Load(object sender, EventArgs e)
        {
            if(_dto.Token is null)
            {
                this.Close();
                frmLogin frm = new frmLogin();
                frm.ShowDialog();
            }
        }

  
        /// <summary>
        /// عرض جميع الحجوزات الفعالة
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmShowAllBooking frmShowAllBooking = new frmShowAllBooking(_dto);
            frmShowAllBooking.ShowDialog();
        }

        /// <summary>
        /// عرض جميع الحجوزات السابقة
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void الحجوزاتالسابقةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllBookingCanceled frm = new frmShowAllBookingCanceled(_dto);
            frm.ShowDialog();
        }

        #endregion

    }
}
