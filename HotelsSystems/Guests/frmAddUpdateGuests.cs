using Hotel.Application.DTOs.GuestDto;
using Service_Layer.Dtos.GuestDto;
using Service_Layer.Servces.GuestServces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelsSystems.Guests
{
    public partial class frmAddUpdateGuests : Form
    {
        #region Enums & Fields

        public enum FormMode
        {
            Add,
            Update
        }

        private readonly FormMode _mode;
        private readonly Guid _UserId;
        private readonly Guid? _guestId;
        private readonly GuestServces _guestServices;

        // Callback delegate to refresh parent form
        public Action OnCompleted;

        #endregion

        #region Constructor

        public frmAddUpdateGuests(Guid UserId, Guid? guestId = null)
        {
            InitializeComponent();

            _UserId = UserId;
            _guestId = guestId;
            _mode = guestId is null ? FormMode.Add : FormMode.Update;

            _guestServices = new GuestServces();
        }

        #endregion

        #region Form Events

        private async void frmAddUpdateGuests_Load(object sender, EventArgs e)
        {
            ConfigureFormByMode();

            if (_mode == FormMode.Update)
                await LoadGuestDataAsync();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_mode == FormMode.Add)
                    await AddGuestAsync();
                else
                    await UpdateGuestAsync();

                OnCompleted?.Invoke();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        #endregion

        #region Core Logic

        /// <summary>
        /// Adds a new guest after validating input.
        /// </summary>
        private async Task AddGuestAsync()
        {
            ValidateForm();

            var dto = BuildAddGuestDto();

            var result = await _guestServices.AddNewGuestServces(dto);
            if (!result)
                throw new Exception("فشل في إضافة بيانات النزيل.");

            MessageBox.Show("تم إضافة بيانات النزيل بنجاح", "نجاح");
        }

        /// <summary>
        /// Updates an existing guest.
        /// </summary>
        private async Task UpdateGuestAsync()
        {
            ValidateForm();

            var dto = BuildUpdateGuestDto();

            var result = await _guestServices.UpdateGuestServces(_guestId, dto);
            if (!result)
                throw new Exception("فشل في تعديل بيانات النزيل.");

            MessageBox.Show("تم تعديل بيانات النزيل بنجاح", "نجاح");
        }

        /// <summary>
        /// Loads guest data for edit mode.
        /// </summary>
        private async Task LoadGuestDataAsync()
        {
            var data = await _guestServices.GetGuestDetilServcesById(_guestId);

            if (data is null)
                throw new Exception("تعذر تحميل بيانات النزيل.");

            txtName.Text = data.Name;
            txtEmail.Text = data.Email;
            txtAddress.Text = data.Address;
            txtPhone.Text = data.PhoneNumber;
            txtcountperson.Text = data.CountPersons.ToString();
            txtnumberID.Text = data.IdentificationNumber.ToString();
            comIDType.Text = data.IDType;

            // Gender mapping
            Male.Checked = data.Gendar;
            feMale.Checked = !data.Gendar;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Validates UI input before sending to service layer.
        /// </summary>
        private void ValidateForm()
        {
            if (_guestServices.NotFoundData(
                    txtName.Text,
                    txtEmail.Text,
                    txtAddress.Text,
                    txtcountperson.Text,
                    txtnumberID.Text,
                    txtPhone.Text))
            {
                throw new Exception("يرجى التأكد من صحة جميع البيانات المدخلة.");
            }

            if (!Male.Checked && !feMale.Checked)
                throw new Exception("يرجى تحديد الجنس.");
        }

        /// <summary>
        /// Builds DTO for add operation.
        /// </summary>
        private AddNewGuestDto BuildAddGuestDto()
        {
            return new AddNewGuestDto
            {
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                CountPersons = int.TryParse(txtcountperson.Text, out int count) ? count : 0,
                IdentificationNumber = int.TryParse(txtnumberID.Text, out int id) ? id : 0,
                IDType = comIDType.Text,
                UserId = _UserId,
                // إذا تم تحديد Male يكون True، إذا Female يكون False
                Gendar = Male.Checked
            };
        }

        /// <summary>
        /// Builds DTO for update operation.
        /// </summary>
        private UpdateGuestDtos BuildUpdateGuestDto()
        {
            return new UpdateGuestDtos
            {
                Name = txtName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                CountPersons = int.Parse(txtcountperson.Text),
                IdentificationNumber = int.Parse(txtnumberID.Text),
                IDType = comIDType.Text,
                UserId = _UserId,
                Gendar = Male.Checked
            };
        }

        /// <summary>
        /// Configures UI based on form mode.
        /// </summary>
        private void ConfigureFormByMode()
        {
            btnSave.Text = _mode == FormMode.Add ? "حفظ" : "تعديل";

            if (_mode == FormMode.Add)
                comIDType.SelectedIndex = 0;
        }

        #endregion

        #region UI Validation

        private void txtcountperson_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Prevent non-numeric input
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        #endregion

        
    }
}
