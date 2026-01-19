using Service_Layer.Dtos.StockMovementDto;
using Service_Layer.Servces.StockMovementServces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace HotelsSystems.StockMovement
{
    public partial class frmshowAllStockMovement : Form
    {

        #region Filde

        public StockMovementServces _servces;

        public string _Tokin = string.Empty;
        public Guid _UserId;

        public frmshowAllStockMovement(string Tokin, Guid UserId)
        {
            _Tokin = Tokin;
            _UserId = UserId;
            InitializeComponent();
            _servces = new StockMovementServces(_Tokin);
        }

        #endregion

        #region Functaion
        public async Task LoadData(FilterStockMovementDto filter)
        {
            var reponseData = await _servces.GetAllStockMovementServces(filter);
            dataGridView1.DataSource = _servces.ToDataTable(reponseData);
            //Header Text
            dataGridView1.Columns[0].HeaderText = "رقم العملية";
            dataGridView1.Columns[1].HeaderText = "اسم المنتج";
            dataGridView1.Columns[2].HeaderText = "نوع العمليه";
            dataGridView1.Columns[3].HeaderText = "الكميه";
            dataGridView1.Columns[4].HeaderText = "البيان";
            dataGridView1.Columns[5].HeaderText = "تاريخ الاستخدام";
            dataGridView1.Columns[6].HeaderText = "مشرف الخدمة";

            comSearshing.SelectedIndex = 0;

            //// Size
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[1].Width = 200;
            dataGridView1.Columns[2].Width = 200;
            dataGridView1.Columns[3].Width = 200;
            dataGridView1.Columns[4].Width = 200;
            dataGridView1.Columns[5].Width = 200;
            dataGridView1.Columns[6].Width = 200;
        }
        #endregion


        #region Event
        private async void frmshowAllStockMovement_Load(object sender, EventArgs e)
        {
            comSearshing.SelectedIndex = 0;

            FilterStockMovementDto filter = new FilterStockMovementDto();
            await LoadData(filter);
            comSearshing.SelectedIndex = 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddUpdateStockMovement frm = new frmAddUpdateStockMovement(_Tokin, _UserId);
            frm.ShowDialog();
        }

        private async void txtSearshing_TextChanged(object sender, EventArgs e)
        {
            FilterStockMovementDto filter = new FilterStockMovementDto();
            if (txtSearshing.Text != null)
            {
                var txtsearsh = txtSearshing.Text.Trim();

                switch (comSearshing.Text)
                {
                    case "اسم المنتج":
                        filter.ItemName = txtsearsh;
                        break;


                    case "الكمية":
                        filter.Quantity = Convert.ToInt32(txtsearsh);
                        break;


                    case "اسم المشرف":
                        filter.UserName = txtsearsh;
                        break;
                }

                await LoadData(filter);
            }
        }




        private async void اخراجتقريرToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);

            // جلب البيانات من الخدمة
            var stockData = await _servces.GetDetilsStockMovementByIdServces(Id);

            // تحويل إلى DataTable
            DataTable dt = _servces.ToDataTable(stockData);

            // مسار مؤقت
            string tempPath = Path.Combine(Path.GetTempPath(), "StockReport.pdf");

            // توليد PDF
             _servces.GeneratePdfFromDataTable(dt, tempPath,"تقرير  حركة المخزون");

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
