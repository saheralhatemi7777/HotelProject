using Service_Layer.Dtos.ItemsDto;
using Service_Layer.Servces.ItemsServces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Items
{
    public partial class frmAddUpdateitems : Form
    {
        #region Enums

        /// <summary>
        /// لتحديد نوع الواجهة عند الاستدعاء (إضافة / تعديل)
        /// </summary>
        public enum ModeForm
        {
            Add = 0,
            Update = 1
        }

        #endregion

        #region Fields

        public ModeForm _Mode;

        private readonly ItemsServces _servces;

        public Guid _userId;
        public int? _itemsId;

        public delegate void Delegation();
        public Delegation dlgt;

        #endregion

        #region Constructor

        public frmAddUpdateitems(string Token, int? ItemId = null)
        {
            InitializeComponent();

            // تهيئة السيرفس
            _servces = new ItemsServces("iujio");

            // تحديد وضع الفورم (إضافة أو تعديل)
            _itemsId = ItemId;
            _Mode = ItemId == null ? ModeForm.Add : ModeForm.Update;
        }

        #endregion

        #region Functions

        //===================
        // إضافة عناصر جديدة
        //===================
        public async Task AddNewItems()
        {
            // التحقق من صحة المدخلات
            if (_servces.NotFoundData(txtname.Text, txtunit.Text, txtprice.Text))
            {
                MessageBox.Show("خطأ: تحقق من صحة البيانات");
                return;
            }

            var data = new AddStockItemDto
            {
                Name = txtname.Text.Trim(),
                Unit = Convert.ToInt32(txtunit.Text.Trim()),
                ProductPrice = Convert.ToInt32(txtprice.Text.Trim()),
                ProductionDate = txtprodactdate.Value,
                ExpirationDate = txtExptedDate.Value,
            };

            if (await _servces.AddNewItemsServces(data))
            {
                MessageBox.Show("تم إضافة بيانات المنتج بنجاح");
                Close();
                dlgt?.Invoke();
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء إضافة البيانات");
            }
        }

        //===================
        // تعديل البيانات
        //===================
        public async Task UpdateItems()
        {
            // التحقق من صحة المدخلات
            if (_servces.NotFoundData(txtname.Text, txtunit.Text, txtprice.Text))
            {
                MessageBox.Show("خطأ: تحقق من صحة البيانات");
                return;
            }

            var data = new UpdateStockItemDto
            {
                Id = _itemsId,
                Name = txtname.Text.Trim(),
                Unit = Convert.ToInt32(txtunit.Text.Trim()),
                ProductPrice = Convert.ToInt32(txtprice.Text.Trim()),
                ProductionDate = txtprodactdate.Value,
                ExpirationDate = txtExptedDate.Value,
            };

            if (await _servces.UpdateItemsServces(data))
            {
                MessageBox.Show("تم تحديث بيانات المنتج بنجاح");
                Close();
                dlgt?.Invoke();
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء تحديث البيانات");
            }
        }

        //===================
        // تحميل البيانات
        //===================
        public async Task LoadDataFromControler()
        {
            var data = await _servces.GetDetilsItemsById(_itemsId);

            if (data != null)
            {
                txtname.Text = data.Name ?? string.Empty;
                txtprice.Text = data.ProductPrice.ToString();
                txtunit.Text = data.Unit.ToString();
                txtExptedDate.Text = data.ExpirationDate.ToString();
                txtprodactdate.Text = data.ProductionDate.ToString();
            }
        }

        #endregion

        #region Events

        // btnClose
        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        // btnSave
        private async void button1_Click(object sender, EventArgs e)
        {
            if (_Mode == ModeForm.Add)
                await AddNewItems();
            else
                await UpdateItems();
        }

        // frmLoad
        private async void frmAddUpdateitems_Load(object sender, EventArgs e)
        {
            if (_Mode == ModeForm.Add)
            {
                btnSave.Text = "اضافة";
            }
            else
            {
                btnSave.Text = "تعديل";
                await LoadDataFromControler();
            }
        }

        private void txtunit_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void txtprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام فقط
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        #endregion
    }
}
