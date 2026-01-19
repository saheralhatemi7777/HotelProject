using Hotel.ServiceLayer.Dtos.BookingDto.FilteringDto;
using HotelsSystems.Items;
using Service_Layer.Dtos.ItemsDto;
using Service_Layer.Servces.BookingServces;
using Service_Layer.Servces.ItemsServces;
using System.Data;
using System.Threading.Tasks;

namespace HotelsSystems.InventoryManagement
{
    public partial class frmShowAllitems : Form
    {
        #region Filde
        public readonly ItemsServces _servces;
        public readonly string _Tokin;


        #endregion

        #region
        public frmShowAllitems(string Tokin)
        {
            InitializeComponent();
            _Tokin = Tokin;
            _servces = new ItemsServces(Tokin);

        }
        //Load Data From Controller
        #endregion

        #region Function
        public async Task LoadData(ShowAllItemsWithFilteringDataDto filter)
        {
            var data = await _servces.GetAllItems(filter);
            dataGridView1.DataSource = _servces.ToDataTable(data);

            //Header Text
            dataGridView1.Columns[0].HeaderText = "رقم المنتج";
            dataGridView1.Columns[1].HeaderText = "اسم المنج";
            dataGridView1.Columns[2].HeaderText = "عدد الوحدات";
            dataGridView1.Columns[3].HeaderText = "سعر الوحدة";
            dataGridView1.Columns[4].HeaderText = "تاريخ الإنتاج";
            dataGridView1.Columns[5].HeaderText = "تاريخ الإنتهاء";
            dataGridView1.Columns[6].HeaderText = "الإجمـــالي";


            //Size
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 300;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 200;
            dataGridView1.Columns[4].Width = 250;
            dataGridView1.Columns[5].Width = 250;
            dataGridView1.Columns[6].Width = 150;

            //style
            dataGridView1.Columns[6].DefaultCellStyle.ForeColor = Color.DarkGreen;


        }
        #endregion

        #region Event
        //LoadDelegation
        private async void frmShowAllitems_Load()
        {
            var filter = new ShowAllItemsWithFilteringDataDto();

            var data = await _servces.GetAllItems(filter);
            dataGridView1.DataSource = _servces.ToDataTable(data);
            comboBox1.SelectedIndex = 0;

        }


        //LoadForm
        private async void frmShowAllitems_Load(object sender, EventArgs e)
        {
            var filter = new ShowAllItemsWithFilteringDataDto();

            await LoadData(filter);
            comboBox1.SelectedIndex = 0;
        }


        //Close
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Add
        private void button1_Click(object sender, EventArgs e)
        {

            frmAddUpdateitems frm = new frmAddUpdateitems(_Tokin, 1);
            frm.dlgt = frmShowAllitems_Load;
            frm.ShowDialog();
        }


        //Filttering
        private async void textBox1_TextChanged(object sender, EventArgs e)
        {
            var filter = new ShowAllItemsWithFilteringDataDto();
            string searchText = textBox1.Text.Trim();

            switch (comboBox1.SelectedItem.ToString())
            {
                case "سعر الوحدة ":
                    if (int.TryParse(searchText, out int price))
                        filter.ProductPrice = price;
                    break;

                case "عدد الوحدات":
                    if (int.TryParse(searchText, out int unit))
                        filter.Unit = unit;
                    break;

                case "اسم المنتج":
                    filter.Name = searchText;
                    break;

            }

            await LoadData(filter);

        }



        //Edit
        private void تعديلبياناتالمنتجToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int ItemId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            if (ItemId > 0)
            {
                frmAddUpdateitems frm = new frmAddUpdateitems("iuj", ItemId);
                frm.dlgt = frmShowAllitems_Load;
                frm.ShowDialog();
            }
        }

        //remove
        private async void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من حذف بيانات هذ العنصر بشكل نهائي من المخزن", "Warnings", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int ItemId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                if (ItemId > 0)
                {
                    await _servces.DeleteItemsServces(ItemId);
                    frmShowAllitems_Load();
                }
            }
        }


        //add
        private void اضافةمنتججديدToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmAddUpdateitems frm = new frmAddUpdateitems(_Tokin, 1);
            frm.dlgt = frmShowAllitems_Load;
            frm.ShowDialog();
        }


        private async void اخراجفاتورةToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            // جلب البيانات من الخدمة
            var stockData = await _servces.GetDetilsItemsById(Id);

            // تحويل إلى DataTable
            DataTable dt = _servces.ToDataTable(stockData);

            // مسار مؤقت
            string tempPath = Path.Combine(Path.GetTempPath(), "StockReport.pdf");

            // توليد PDF
            _servces.GeneratePdfFromDataTable(dt, tempPath, "تقرير  مخزون");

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
