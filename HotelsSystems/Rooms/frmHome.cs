using HotelsSystems.Booking;
using Service_Layer.Dtos.RoomDto;
using Service_Layer.Servces.Roomservces;
using Service_Layer.Servces.UserServsecs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Service_Layer.Dtos.UserDto.UsareDto;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HotelsSystems
{
    public partial class frmHome : Form
    {
        #region Filde
        private readonly RoomServces _Servces;
        private ContextMenuStrip roomMenu;

        private string _Tokin=string.Empty;
        private Guid _UserId;

        #endregion

        #region Constoractor
        public frmHome(Guid UserId,string Tokin)
        {
            _UserId = UserId;
            InitializeComponent();
            _Tokin = Tokin;

          
            _Servces = new RoomServces();

        }

        #endregion

        #region Functions
        public void StyleRooms(List<RoomDto> rooms)
        {
            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();

            foreach (var room in rooms)
            {
                // ===== لون الغرفة حسب الحالة =====
                Color statusColor = room.Status switch
                {
                    "فارغ" => Color.FromArgb(180, 230, 180),
                    "محجوز" => Color.FromArgb(240, 180, 180),
                    "قيد التنظيف" => Color.FromArgb(245, 245, 180),
                    _ => Color.LightGray
                };

                // ===== ContextMenuStrip مستقل لكل غرفة =====
                ContextMenuStrip menu = new ContextMenuStrip();

                // زر الحجز يظهر فقط إذا الغرفة فارغة
                if (room.Status == "فارغ")
                {
                    var bookItem = new ToolStripMenuItem("حجز الغرفة");
                    bookItem.Tag = room.roomId;
                    bookItem.Click += RoomBook_Click;
                    menu.Items.Add(bookItem);

                    var cleanItem = new ToolStripMenuItem("تنظيف الغرفة");
                    cleanItem.Tag = room.roomId;
                    cleanItem.Click += RoomClean_Click;
                    menu.Items.Add(cleanItem);

                    var detailsItem = new ToolStripMenuItem("تفاصيل الغرفة");
                    detailsItem.Tag = room.roomId;
                    detailsItem.Click += RoomDetails_Click;
                    menu.Items.Add(detailsItem);
                }
                else if (room.Status == "قيد التنظيف")
                {
                    var cleanedItem = new ToolStripMenuItem("تم التنظيف");
                    cleanedItem.Tag = room.roomId;
                    cleanedItem.Click += RoomCleanOk_Click;
                    menu.Items.Add(cleanedItem);

                    var detailsItem = new ToolStripMenuItem("تفاصيل الغرفة");
                    detailsItem.Tag = room.roomId;
                    detailsItem.Click += RoomDetails_Click;
                    menu.Items.Add(detailsItem);
                }
                else if (room.Status == "محجوز")
                {
                    var detailsItem = new ToolStripMenuItem("تفاصيل الغرفة");
                    detailsItem.Tag = room.roomId;
                    detailsItem.Click += RoomDetails_Click;
                    menu.Items.Add(detailsItem);
                }

                // ===== إنشاء كرت الغرفة =====
                GroupBox roomBox = new GroupBox
                {
                    Text = $"غرفة رقم: {room.RoomNumber}",
                    Font = new Font("Tahoma", 11, FontStyle.Bold),
                    Width = 300,
                    Height = 260,
                    Margin = new Padding(12),
                    Tag = room.roomId, // المعرف محفوظ هنا 
                    BackColor = statusColor,
                    Cursor = Cursors.Hand,
                    ContextMenuStrip = menu
                };

                // ===== Panel داخلي =====
                Panel cardPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Padding = new Padding(10)
                };

                // شريط الحالة
                Panel statusBar = new Panel
                {
                    Height = 6,
                    Dock = DockStyle.Top,
                    BackColor = statusColor
                };
                cardPanel.Controls.Add(statusBar);

                // ===== TableLayout =====
                TableLayoutPanel table = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 5,
                    Padding = new Padding(0, 10, 0, 0)
                };
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

                void AddCenteredLabel(string text)
                {
                    table.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
                    table.Controls.Add(new Label
                    {
                        Text = text,
                        Font = new Font("Tahoma", 11),
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    });
                }

                AddCenteredLabel($"الحالة: {room.Status}");
                AddCenteredLabel($"النوع: {room.RoomType}");
                AddCenteredLabel($"السعر: {room.PriceRoom}");
                AddCenteredLabel($"الطابق: {room.Floor}");
                AddCenteredLabel($"المميزات: {room.Features}");

                cardPanel.Controls.Add(table);
                roomBox.Controls.Add(cardPanel);

                // ===== Hover Effect =====
                Color hoverColor = ControlPaint.Light(statusColor, 0.2f);
                void ApplyHover(Control ctrl)
                {
                    ctrl.MouseEnter += (s, e) => roomBox.BackColor = hoverColor;
                    ctrl.MouseLeave += (s, e) => roomBox.BackColor = statusColor;
                }

                ApplyHover(roomBox);
                ApplyHover(cardPanel);
                ApplyHover(table);
                foreach (Control c in table.Controls) ApplyHover(c);

                flowLayoutPanel1.Controls.Add(roomBox);
            }

            flowLayoutPanel1.ResumeLayout();
        }


        // تهيئة الخدمة قبل أي استخدام
        private async Task CreateRoomBoxes()
        {
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.Controls.Clear();

            var filter = new RoomDto();
            var rooms = await _Servces.GetAllRoomAsync(filter);
            StyleRooms(rooms);

        }


        public async void frmHome_Load()
        {
            await CreateRoomBoxes();
            comboBox1.SelectedIndex = 0;
        }

        #endregion

        #region Event
        private async void frmHome_Load(object sender, EventArgs e)
        {
            await CreateRoomBoxes();
            comboBox1.SelectedIndex = 0;
        }

        private async void RoomDetails_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.Tag != null)
            {
                Guid roomId = Guid.Parse(item.Tag.ToString());


                frmRoomDetils frm = new frmRoomDetils(roomId);
                frm.ShowDialog();
            }
        }

        //اضافة حجز
        private void RoomBook_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem item && item.Tag != null)
            {
                Guid roomId = Guid.Parse(item.Tag.ToString());

                frmAddNewBooking frmAddNewBooking = new frmAddNewBooking(_Tokin,roomId,_UserId);
                frmAddNewBooking.dlgt += frmHome_Load;
                frmAddNewBooking.ShowDialog();
            }
        }

        private async void RoomClean_Click(object sender, EventArgs e)
        {
            string StatusRoom = "قيد التنظيف";

            if (sender is ToolStripMenuItem item && item.Tag != null)
            {
                Guid roomId = Guid.Parse(item.Tag.ToString());

                if (MessageBox.Show($"هل انت متاكد  من نقل هذ الغرفة الى حاله التنظيف", "Update", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    await _Servces.UpdateStatus(roomId, StatusRoom);
                    frmHome_Load(sender, e);
                }
            }

        }

        private async void RoomCleanOk_Click(object sender, EventArgs e)
        {

            string StatusRoom = "فارغ";

            if (sender is ToolStripMenuItem item && item.Tag != null)
            {
                Guid roomId = Guid.Parse(item.Tag.ToString());

                if (MessageBox.Show($"هل انت متاكد  من تفريغ هذ الغرفة ", "Update", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    await _Servces.UpdateStatus(roomId, StatusRoom);
                    frmHome_Load(sender, e);
                }
            }

        }

        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null)
                    return;

                string searchText = textBox1.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    var allRooms = await _Servces.GetAllRoomAsync(new RoomDto());
                    StyleRooms(allRooms);
                    return;
                }

                if (searchText.Length < 2)
                    return;

                var filter = new RoomDto();
                string selectedFilter = comboBox1.SelectedItem.ToString();

                switch (selectedFilter)
                {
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

                var rooms = await _Servces.GetAllRoomAsync(filter);
                StyleRooms(rooms);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion
    }
}
            
    


            
            
    
