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

namespace HotelsSystems
{
    public partial class frmRoomDetils : Form
    {
        private readonly RoomServces _Servces;
        private readonly IHttpClientFactory _httpClient;
        public Guid _Id;
        public frmRoomDetils(Guid Id)
        {
            InitializeComponent();
            _Servces = new RoomServces();
            _Id = Id;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public async void RoomData()
        {
            var room = await _Servces.GetDetilsRoomAsync(_Id);
            txtroomnumber.Text = room.RoomNumber.ToString();
            txtcity.Text =room.RoomCapacity.ToString();
            txtprice.Text =room.PriceRoom.ToString();
            txtfutur.Text =room.Features.ToString();
            txtstatuse.Text =room.Status.ToString();  
            txtdescription.Text=room.Descreption.ToString();
            txtroomtype.Text =room.RoomType.ToString();
            txtfloor.Text = room.Floor.ToString();
            pichar.ImageLocation = room.ImageRoom ?? "لا يوجد بيانات";
        }

        private void frmRoomDetils_Load(object sender, EventArgs e)
        {
            RoomData();
        }
    }
}
