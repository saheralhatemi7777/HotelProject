using HotelsSystem.Users;
using HotelsSystems;
using HotelsSystems.Auth;
using HotelsSystems.Guests;
using HotelsSystems.InventoryManagement;
using HotelsSystems.Items;
using HotelsSystems.Rooms;
using Service_Layer.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystem
{
    public partial class FrmMainSystem : Form
    {
        private LoginResponseDto _dto;
        public FrmMainSystem(LoginResponseDto login)
        {
            InitializeComponent();
            _dto = login;
        }

        #region Events

        /// <summary>
        /// الحجوزات الشاشة الرئيسية
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void الحجوزاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMainScreen frm = new frmMainScreen(_dto);
            frm.ShowDialog();
        }

      
        /// <summary>
        /// عرض الصفحة الرئيسية صفحة عرض الغرف وانشاء الحجوزات
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmHome home = new frmHome(_dto.UserId, _dto.Token);
            home.ShowDialog();
        }

        /// <summary>
        /// ادارة مستخدمي النظام
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void اعداداتالمستخدمينToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmUsers frm = new frmUsers(_dto.Token);
            frm.ShowDialog();
        }

        /// <summary>
        /// اعدادات النظام
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void اعداداتالنظامToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowAllRooms frmAddNewRooms = new frmShowAllRooms();
            frmAddNewRooms.ShowDialog();
        }

        /// <summary>
        /// تحميل الواجهة
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMainSystem_Load(object sender, EventArgs e)
        {

            // تمكين الصلاحيات
            //switch (_dto.Role)
            //{
            //    case "Admin":
            //        // كل شيء ظاهر للمسؤول
            //        break;
            //    case "Employee":
            //    case "User":
            //        // إخفاء العناصر الغير مسموح بها
            //        setting.Visible = false;
            //        InventoryManagement.Visible = false;
            //        break;
            //    default:
            //        // أي حالة غير معروفة
            //        setting.Visible = false;
            //        InventoryManagement.Visible = false;
            //        break;
            //}
            //if(_dto.Token is null)
            //{
            //    this.Close();
            //    frmLogin frm = new frmLogin();
            //    frm.ShowDialog();
            //}
        }

        /// <summary>
        /// ادارة النزلاء
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Guets_Click(object sender, EventArgs e)
        {
            frmShowAllGuests frm = new frmShowAllGuests(_dto.UserId);
            frm.ShowDialog();
        }

        /// <summary>
        /// ادارة الحجوزات
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void InventoryManagement_Click(object sender, EventArgs e)
        {
            frmMinDepartment frm = new frmMinDepartment(_dto);
            frm.ShowDialog();

        }

        /// <summary>
        /// تسجيل الخروج
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void jToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من تسجيل الخروج من النظام", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                frmLogin frm = new frmLogin();
                frm.ShowDialog();
            }
        }

#endregion

    }
}
