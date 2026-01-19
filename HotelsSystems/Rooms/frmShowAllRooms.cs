using Service_Layer.Dtos.RoomDto;
using Service_Layer.Servces.Roomservces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace HotelsSystems.Rooms
{
    public partial class frmShowAllRooms : Form
    {

        Guid _userId = Guid.Empty;

        private RoomServces _Servces;
        public frmShowAllRooms()
        {
            InitializeComponent();
            _Servces = new RoomServces();
        }

        #region Function

        private async void ReloadRooms()
        {
            RoomDto room = new RoomDto();
            var roomlist = await _Servces.GetAllRoomAsync(room);
            dataGridView1.DataSource = _Servces.ToDataTable(roomlist);
            comboBox1.SelectedIndex = 0;

        }

        #endregion

        #region Event

        private async void frmShowAllRooms_Load(object sender, EventArgs e)
        {

            RoomDto room = new RoomDto();
            var roomlist = await _Servces.GetAllRoomAsync(room);


            dataGridView1.DataSource = _Servces.ToDataTable(roomlist);
            dataGridView1.Columns[0].Visible = false;
            dataGridView1.Columns[10].Width = 300;

            comboBox1.SelectedIndex = 0;
        }


        private void عرضالتفاصيلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRoomDetils frmRoom = new frmRoomDetils(Guid.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString()));
            frmRoom.ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            Guid userId = _userId; // أو من أي مكان تحفظ فيه المستخدم

            frmAddUpdateRooms frm = new frmAddUpdateRooms(userId);
            frm.dlgt = ReloadRooms;
            frm.ShowDialog();

        }


        private void اضافةمكانجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Guid userId = _userId; // أو من أي مكان تحفظ فيه المستخدم

            frmAddUpdateRooms frm = new frmAddUpdateRooms(userId);
            frm.dlgt = ReloadRooms;
            frm.ShowDialog();
        }

        private void تعديلالبياناتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;

            Guid userId = _userId;
            Guid roomId = Guid.Parse(dataGridView1.CurrentRow.Cells["RoomId"].Value.ToString());

            frmAddUpdateRooms frm = new frmAddUpdateRooms(userId, roomId);
            frm.dlgt = ReloadRooms;
            frm.ShowDialog();
        }

        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                    return;

                var filter = new RoomDto();
                string searchText = textBox1.Text.Trim();
                string selectedFilter = comboBox1.SelectedItem.ToString();

                switch (selectedFilter)
                {
                    case "None":
                        textBox1.Visible = false;
                      return;
                        case "رقم الغرفة":

                        if (!int.TryParse(searchText, out int roomNumber))
                            return;
                        filter.RoomNumber = roomNumber;
                        break;

                    case "النوع":
                        filter.RoomType = searchText;
                        break;

                    case "المميزات":
                        filter.Features = searchText;
                        break;

                    case "حالة الغرفة":
                        filter.Status = searchText;
                        break;

                    case "الطابق":
                        filter.Floor = searchText;
                        break;
                }
                var roomlist = await _Servces.GetAllRoomAsync(filter);


                dataGridView1.DataSource = _Servces.ToDataTable(roomlist);
                dataGridView1.Columns[0].Visible = false;
                dataGridView1.Columns[10].Width = 300;
                ReloadRooms();
            }
            catch (Exception ex)
            {

            }
        }
        #endregion

    }
}
