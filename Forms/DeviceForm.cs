using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class DeviceForm : Form
    {
        private readonly int? _deviceId; // null - добавление, не null - редактирование
        
        private readonly TextBox _txtType = new TextBox();
        private readonly TextBox _txtFault = new TextBox();
        private readonly NumericUpDown _numLifetime = new NumericUpDown();
        private readonly TextBox _txtWarranty = new TextBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();
        
        public DeviceForm()
        {
            InitializeComponent();
            Text = "Добавить устройство";
        }

        public DeviceForm(int id, string type, string fault, int lifetime, string warranty)
        {
            _deviceId = id;
            InitializeComponent();
            Text = "Редактировать устройство";

            _txtType.Text = type ?? string.Empty;
            _txtFault.Text = fault ?? string.Empty;
            _numLifetime.Value = lifetime;
            _txtWarranty.Text = warranty ?? string.Empty;
        }
        
        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Устройство";
            ClientSize = new System.Drawing.Size(420, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            var lblType = new Label { Text = "Тип устройства *", Left = 20, Top = 20 };
            _txtType.SetBounds(20, 45, 360, 25);
            _txtType.MaxLength = 100;

            var lblFault = new Label { Text = "Тип поломки *", Left = 20, Top = 80 };
            _txtFault.SetBounds(20, 105, 360, 25);
            _txtFault.MaxLength = 200;

            var lblLifetime = new Label { Text = "Срок эксплуатации (мес.)", Left = 20, Top = 140 };
            _numLifetime.SetBounds(20, 165, 360, 25);
            _numLifetime.Minimum = 0;
            _numLifetime.Maximum = 500;
            _numLifetime.Value = 24;

            var lblWarranty = new Label { Text = "Условия гарантии", Left = 20, Top = 200 };
            _txtWarranty.SetBounds(20, 225, 360, 25);
            _txtWarranty.MaxLength = 300;

            _btnSave.Text = "Сохранить";
            _btnSave.SetBounds(20, 265, 160, 30);
            _btnSave.Click += OnSaveButtonClick;
            StylePrimaryButton(_btnSave);

            _btnCancel.Text = "Отмена";
            _btnCancel.SetBounds(200, 265, 160, 30);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            StyleSecondaryButton(_btnCancel);

            Controls.AddRange(new Control[]
            {
                lblType, _txtType,
                lblFault, _txtFault,
                lblLifetime, _numLifetime,
                lblWarranty, _txtWarranty,
                _btnSave, _btnCancel
            });

            ResumeLayout(false);
        }

        private void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 204);
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(0, 122, 204);
            button.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            button.Cursor = Cursors.Hand;
        }
        
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(_txtType.Text))
            {
                ShowValidationError("Тип устройства обязателен для заполнения", _txtType);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtFault.Text))
            {
                ShowValidationError("Тип поломки обязателен для заполнения", _txtFault);
                return false;
            }

            if (_numLifetime.Value < 0)
            {
                ShowValidationError("Срок эксплуатации не может быть отрицательным", _numLifetime);
                return false;
            }

            return true;
        }

        private void ShowValidationError(string message, Control control)
        {
            MessageBox.Show(message, "Ошибка валидации",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
        
        private void OnSaveButtonClick(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                SaveDevice();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDevice()
        {
            using var connection = Db.GetConnection();
            connection.Open();

            if (_deviceId == null)
            {
                var command = new SqlCommand(
                    @"INSERT INTO Устройство 
                      (Тип_устройства, Тип_поломки, Срок_эксплуатации, Условия_гарантии)
                      VALUES (@type, @fault, @lifetime, @warranty)", 
                    connection);

                command.Parameters.AddWithValue("@type", _txtType.Text.Trim());
                command.Parameters.AddWithValue("@fault", _txtFault.Text.Trim());
                command.Parameters.AddWithValue("@lifetime", (int)_numLifetime.Value);
                command.Parameters.AddWithValue("@warranty", 
                    string.IsNullOrWhiteSpace(_txtWarranty.Text) ? DBNull.Value : _txtWarranty.Text.Trim());

                command.ExecuteNonQuery();
            }
            else
            {
                var command = new SqlCommand(
                    @"UPDATE Устройство 
                      SET Тип_устройства = @type,
                          Тип_поломки = @fault,
                          Срок_эксплуатации = @lifetime,
                          Условия_гарантии = @warranty
                      WHERE ID_Устройства = @id", 
                    connection);

                command.Parameters.AddWithValue("@id", _deviceId);
                command.Parameters.AddWithValue("@type", _txtType.Text.Trim());
                command.Parameters.AddWithValue("@fault", _txtFault.Text.Trim());
                command.Parameters.AddWithValue("@lifetime", (int)_numLifetime.Value);
                command.Parameters.AddWithValue("@warranty", 
                    string.IsNullOrWhiteSpace(_txtWarranty.Text) ? DBNull.Value : _txtWarranty.Text.Trim());

                command.ExecuteNonQuery();
            }
        }
    }
}