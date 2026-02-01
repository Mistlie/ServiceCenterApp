using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class ConsumerForm : Form
    {
        private readonly int? _consumerId; // null - добавление, не null - редактирование
        
        private readonly TextBox _txtFio = new TextBox();
        private readonly TextBox _txtEmail = new TextBox();
        private readonly TextBox _txtPhone = new TextBox();
        private readonly TextBox _txtLogin = new TextBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();
        
        public ConsumerForm()
        {
            InitializeComponent();
            Text = "Добавить потребителя";
        }

        public ConsumerForm(int id, string fio, string email, string phone)
        {
            _consumerId = id;
            InitializeComponent();
            Text = "Редактировать потребителя";

            _txtFio.Text = fio;
            _txtEmail.Text = email;
            _txtPhone.Text = phone ?? string.Empty;

            LoadLoginFromDatabase();
        }
        
        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Потребитель";
            ClientSize = new System.Drawing.Size(400, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            var lblFio = new Label { Text = "ФИО *", Left = 20, Top = 20 };
            _txtFio.SetBounds(20, 45, 340, 25);
            _txtFio.MaxLength = 100;

            var lblEmail = new Label { Text = "Email *", Left = 20, Top = 80 };
            _txtEmail.SetBounds(20, 105, 340, 25);
            _txtEmail.MaxLength = 100;

            var lblPhone = new Label { Text = "Телефон", Left = 20, Top = 140 };
            _txtPhone.SetBounds(20, 165, 340, 25);
            _txtPhone.MaxLength = 20;

            var lblLogin = new Label { Text = "Логин *", Left = 20, Top = 200 };
            _txtLogin.SetBounds(20, 225, 340, 25);
            _txtLogin.MaxLength = 50;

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
                lblFio, _txtFio,
                lblEmail, _txtEmail,
                lblPhone, _txtPhone,
                lblLogin, _txtLogin,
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
        
        private void LoadLoginFromDatabase()
        {
            if (_consumerId == null) return;

            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var command = new SqlCommand(
                    "SELECT Логин FROM Потребитель WHERE ID_Потребителя = @id", 
                    connection);
                command.Parameters.AddWithValue("@id", _consumerId);

                var result = command.ExecuteScalar();
                _txtLogin.Text = result?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(_txtFio.Text))
            {
                ShowValidationError("ФИО обязательно для заполнения", _txtFio);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtEmail.Text))
            {
                ShowValidationError("Email обязателен для заполнения", _txtEmail);
                return false;
            }

            if (!IsValidEmail(_txtEmail.Text))
            {
                ShowValidationError("Введите корректный email адрес", _txtEmail);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtLogin.Text))
            {
                ShowValidationError("Логин обязателен для заполнения", _txtLogin);
                return false;
            }

            if (!IsLoginUnique())
            {
                ShowValidationError("Этот логин уже используется другим пользователем", _txtLogin);
                return false;
            }

            if (!IsEmailUnique())
            {
                ShowValidationError("Этот email уже используется другим пользователем", _txtEmail);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }

        private bool IsLoginUnique()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var query = @"SELECT COUNT(*) FROM Потребитель 
                            WHERE Логин = @login AND ID_Потребителя != @id";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());
                command.Parameters.AddWithValue("@id", (object)_consumerId ?? DBNull.Value);

                var count = Convert.ToInt32(command.ExecuteScalar());
                return count == 0;
            }
            catch
            {
                return false;
            }
        }

        private bool IsEmailUnique()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var query = @"SELECT COUNT(*) FROM Потребитель 
                            WHERE Электронная_почта = @email AND ID_Потребителя != @id";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@email", _txtEmail.Text.Trim());
                command.Parameters.AddWithValue("@id", (object)_consumerId ?? DBNull.Value);

                var count = Convert.ToInt32(command.ExecuteScalar());
                return count == 0;
            }
            catch
            {
                return false;
            }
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
                SaveConsumer();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveConsumer()
        {
            using var connection = Db.GetConnection();
            connection.Open();

            if (_consumerId == null)
            {
                var command = new SqlCommand(
                    @"INSERT INTO Потребитель 
                      (ФИО, Электронная_почта, Номер_телефона, Логин)
                      VALUES (@fio, @email, @phone, @login)", 
                    connection);

                command.Parameters.AddWithValue("@fio", _txtFio.Text.Trim());
                command.Parameters.AddWithValue("@email", _txtEmail.Text.Trim());
                command.Parameters.AddWithValue("@phone", 
                    string.IsNullOrWhiteSpace(_txtPhone.Text) ? DBNull.Value : _txtPhone.Text.Trim());
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());

                command.ExecuteNonQuery();
            }
            else
            {
                var command = new SqlCommand(
                    @"UPDATE Потребитель 
                      SET ФИО = @fio,
                          Электронная_почта = @email,
                          Номер_телефона = @phone,
                          Логин = @login
                      WHERE ID_Потребителя = @id", 
                    connection);

                command.Parameters.AddWithValue("@id", _consumerId);
                command.Parameters.AddWithValue("@fio", _txtFio.Text.Trim());
                command.Parameters.AddWithValue("@email", _txtEmail.Text.Trim());
                command.Parameters.AddWithValue("@phone", 
                    string.IsNullOrWhiteSpace(_txtPhone.Text) ? DBNull.Value : _txtPhone.Text.Trim());
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());

                command.ExecuteNonQuery();
            }
        }
    }
}