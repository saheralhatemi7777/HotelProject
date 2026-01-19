using Hotel.Application.DTOs.ItemsDto;
using Service_Layer.Dtos.StockMovementDto;
using Service_Layer.Servces.ItemsServces;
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

namespace HotelsSystems.StockMovement
{
    public partial class frmAddUpdateStockMovement : Form
    {

        private readonly StockMovementServces _servces;
        private readonly ItemsServces _servcesitems;
        private string _Tokin = string.Empty;

        private int _ItemId = 0;
        private Guid _UserId;
        public frmAddUpdateStockMovement(string tokin, Guid UserId)
        {
            InitializeComponent();
            _Tokin = tokin;
            _UserId = UserId;
            _servces = new StockMovementServces(_Tokin);
            _servcesitems = new ItemsServces(_Tokin);
        }

        #region  Function

        public async Task AddStockMovement()
        {
            if (!_servcesitems.NotFoundData(txtNotes.Text, txtQuantityOut.Text, comType.Text, _ItemId.ToString()))
            {
                var data = new AddNewStockMovementDto
                {
                    ItemId = _ItemId,
                    Date = DateTime.Now,
                    Note = txtNotes.Text.Trim(),
                    Quantity = Convert.ToInt32(txtQuantityOut.Text.Trim()),
                    Type = 1,
                    UserId = _UserId,
                };


                //============
                var items = new UpdateUnitOfItem
                {
                    ItemId = _ItemId,
                    Unit = Convert.ToInt32(txtQuantityOut.Text)
                };

                if (await _servcesitems.UpdateUnitOfItemsServces(items))
                {
                    if (await _servces.AddNewStockMovementServces(data))
                    {
                        MessageBox.Show("تم اضافة البيانات بنجاح الى مخزن الحركات اليومية");
                    }
                    else
                    {
                        MessageBox.Show("لا يوجد بيانات حدث خطاء");
                    }

                }
                else
                {
                    MessageBox.Show("حدث خطاءاثناء اضافة الكمية المراد استخدامها تحقق من الكمية الموجودة في المخزن");
                }
                //=========
            }
            else
            {
                MessageBox.Show("حدث خطاء تحقق من صحة البيانات ");
            }
        }

        public async Task GetItemsDeteils()
        {
            if (txtSearshing.Text is not null)
            {
                var Data = await _servcesitems.GetDetilsItemsByNameServces(txtSearshing.Text);
                if (Data != null)
                {
                    LabName.Text = Data.Name;
                    LabQuantity.Text = Data.Unit.ToString();
                    LabpriceUnit.Text = Data.ProductPrice.ToString();
                    _ItemId = Data.Id;
                }
                else
                {
                    MessageBox.Show("لا يوجد بيانات عنصر بهذ الاسم");
                }
            }
        }

        #endregion


        #region Event
        private void btnClosed_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            await AddStockMovement();
        }

        private async void btnSearshing_Click(object sender, EventArgs e)
        {
            await GetItemsDeteils();
        }

        private void frmAddUpdateStockMovement_Load(object sender, EventArgs e)
        {
            comType.SelectedIndex = 0;

        }

        #endregion
    }
}
