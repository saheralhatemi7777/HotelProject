using Service_Layer.Dtos.RoomDto;
using Service_Layer.Servces.Roomservces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Rooms
{
    public partial class frmAddUpdateRooms : Form
    {

        #region Enum
        // =========================
        // Enum لتحديد وضع الفورم
        // =========================
        public enum FormMode
        {
            Add = 0,
            Update = 1
        }

        #endregion

        #region Filde
        private readonly FormMode _mode;
        private readonly RoomServces _services;
        private readonly Guid _userId;
        private readonly Guid? _roomId;

        // =========================
        // Delegation
        // =========================

        public delegate void Delegation();
        public Delegation dlgt;
        #endregion
        #region Constructor
        // =========================
        // Constructor
        // =========================
        public frmAddUpdateRooms(Guid userId, Guid? roomId = null)
        {
            InitializeComponent();

            _services = new RoomServces();
            _userId = userId;
            _roomId = roomId;

            _mode = roomId == null ? FormMode.Add : FormMode.Update;
        }

        #endregion

        #region Event
        // =========================
        // Form Load
        // =========================
        private async void frmAddUpdateRooms_Load(object sender, EventArgs e)
        {
            if (_mode == FormMode.Update)
            {
                Text = "Update Room";
                button1.Text = "Update";
                await LoadRoomDetails();
            }
            else
            {
                Text = "Add New Room";
                button1.Text = "Add";
                comRoomStatuse.SelectedIndex = 0;
                comtype.SelectedIndex = 0;
            }
        }

        #endregion
        #region Function
        // =========================
        // Add Room
        // =========================
        private async Task AddNewRoom()
        {
            if (_services.NotFoundData(
                txtRoomNumber.Text,
                comtype.Text,
                comRoomStatuse.Text,
                feauear.Text,
                txtfloor.Text,
                size.Text))
            {
                MessageBox.Show("حدث خطأ، تحقق من تكامل البيانات");
                return;
            }

            var dto = new CreateRoomDto
            {
                RoomNumber = int.Parse(txtRoomNumber.Text),
                RoomType = comtype.Text,
                PriceRoom = int.Parse(price.Text),
                Status = comRoomStatuse.Text,
                Features = feauear.Text,
                Floor = txtfloor.Text,
                Descreption = string.IsNullOrWhiteSpace(descrption.Text) ? "لا يوجد" : descrption.Text,
                RoomCapacity = size.Text,
                ImageRoom = pichar.ImageLocation ?? "لا يوجد صور",
                UserId = Guid.Parse("0098293f-45d1-4e91-91dd-06e15fc830c0".ToString())
            };

            var result = await _services.AddNewRooms(dto);

            if (result is false)
            {
                MessageBox.Show("حدث خطأ أثناء إضافة البيانات");
                return;
            }

            MessageBox.Show("تمت إضافة الغرفة بنجاح");
            Close();
        }

        // =========================
        // Update Room
        // =========================
        private async Task UpdateRoom()
        {
            if (_roomId == null)
                return;

            var dto = new UpdateRoomDto
            {
                RoomNumber = int.Parse(txtRoomNumber.Text),
                RoomType = comtype.Text,
                PriceRoom = int.Parse(price.Text),
                Status = comRoomStatuse.Text,
                Features = feauear.Text,
                Floor = txtfloor.Text,
                Descreption = descrption.Text,
                RoomCapacity = size.Text,
                ImageRoom = pichar.ImageLocation ?? "لا يوجد صورة",
                UserId = Guid.Parse("0098293f-45d1-4e91-91dd-06e15fc830c0".ToString())

            };

            var result = await _services.UpdateRoomData(_roomId, dto);

            if (!result)
            {
                MessageBox.Show("فشل تعديل البيانات");
                return;
            }

            MessageBox.Show("تم تعديل البيانات بنجاح");
            this.Close();
        }

        // =========================
        // Load Room Details (Update)
        // =========================
        private async Task LoadRoomDetails()
        {
            if (_roomId == null)
                return;

            var data = await _services.GetDetilsRoom(_roomId);

            txtRoomNumber.Text = data.RoomNumber.ToString();
            txtfloor.Text = data.Floor;
            price.Text = data.PriceRoom.ToString();
            descrption.Text = data.Descreption;
            comRoomStatuse.Text = data.Status;
            size.Text = data.RoomCapacity;
            comtype.Text = data.RoomType;
            feauear.Text = data.Features;
            pichar.ImageLocation = data.ImageRoom;
            comRoomStatuse.Enabled = false;
        }

        #endregion

        #region Event

        // =========================
        // Close Button
        // =========================
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // =========================
        // Numeric Only (Price)
        // =========================
        private void price_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // =========================
        // Save Button
        // =========================
        private async void button1_Click(object sender, EventArgs e)
        {
            if (_mode == FormMode.Add)
                await AddNewRoom();
            else
                await UpdateRoom();
            dlgt?.Invoke();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Title = "اختر صورة";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;

                pichar.ImageLocation = imagePath;
            }
        }

        #endregion
    }
}
