using HotelsSystems.InventoryManagement;
using HotelsSystems.StockMovement;
using Service_Layer.Dtos.Auth;
using System;
using System.Windows.Forms;

namespace HotelsSystems.Items
{
    public partial class frmMinDepartment : Form
    {
        #region Fields

        public LoginResponseDto _login;

        #endregion

        #region Constructor

        public frmMinDepartment(LoginResponseDto login)
        {
            _login = login;
            InitializeComponent();
        }

        #endregion

        #region Events

        private void frmMinDepartment_Load(object sender, EventArgs e)
        {
            // يمكن إضافة أي منطق تحميل مستقبلاً
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // عرض جميع العناصر
            frmShowAllitems frm = new frmShowAllitems(_login.Token);
            frm.ShowDialog();
        }

        private void الحجوزاتالسابقةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // عرض جميع حركات المخزون
            frmshowAllStockMovement frm =
                new frmshowAllStockMovement(_login.Token, _login.UserId);

            frm.ShowDialog();
        }

        #endregion
    }
}
