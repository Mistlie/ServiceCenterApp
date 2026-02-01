using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class EmployeeForm : Form
    {
        private readonly int? _employeeId; // null - добавление, не null - редактирование
        
        private readonly TextBox _txtFio = new TextBox();
        private readonly TextBox _txtPosition = new TextBox();
        private readonly TextBox _txtLogin = new TextBox();
        private readonly TextBox _txtSeries = new TextBox();
        private readonly TextBox _txtNumber = new TextBox();
        private readonly TextBox _txtPhone = new TextBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();
        
        public EmployeeForm()
        {
            InitializeComponent();
            Text = "Добавить сотрудника";
        }

        public EmployeeForm(int id, string login, string fio, string position, string series, string number, string phone)
        {
            _employeeId = id;
            InitializeComponent();
            Text = "Редактировать сотрудника";

            _txtLogin.Text = login ?? string.Empty;
            _txtFio.Text = fio ?? string.Empty;
            _txtPosition.Text = position ?? string.Empty;
            _txtSeries.Text = series ?? string.Empty;
            _txtNumber.Text = number ?? string.Empty;
            _txtPhone.Text = phone ?? string.Empty;
        }
        
        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Сотрудник";
            ClientSize = new System.Drawing.Size(420, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            int left = 20;
            int width = 360;
            int top = 20;

            var lblFio = new Label { Text = "ФИО *", Left = left, Top = top };
            _txtFio.SetBounds(left, top += 25, width, 25);
            _txtFio.MaxLength = 100;

            var lblPosition = new Label { Text = "Должность *", Left = left, Top = top += 35 };
            _txtPosition.SetBounds(left, top += 25, width, 25);
            _txtPosition.MaxLength = 100;

            var lblLogin = new Label { Text = "Логин *", Left = left, Top = top += 35 };
            _txtLogin.SetBounds(left, top += 25, width, 25);
            _txtLogin.MaxLength = 50;

            var lblSeries = new Label { Text = "Серия паспорта *", Left = left, Top = top += 35 };
            _txtSeries.SetBounds(left, top += 25, width, 25);
            _txtSeries.MaxLength = 4;

            var lblNumber = new Label { Text = "Номер паспорта *", Left = left, Top = top += 35 };
            _txtNumber.SetBounds(left, top += 25, width, 25);
            _txtNumber.MaxLength = 6;

            var lblPhone = new Label { Text = "Телефон *", Left = left, Top = top += 35 };
            _txtPhone.SetBounds(left, top += 25, width, 25);
            _txtPhone.MaxLength = 20;

            _btnSave.Text = "Сохранить";
            _btnSave.SetBounds(left, top += 40, 160, 30);
            _btnSave.Click += OnSaveButtonClick;
            StylePrimaryButton(_btnSave);

            _btnCancel.Text = "Отмена";
            _btnCancel.SetBounds(left + 180, top, 160, 30);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            StyleSecondaryButton(_btnCancel);


            Controls.AddRange(new Control[]
            {
                lblFio, _txtFio,
                lblPosition, _txtPosition,
                lblLogin, _txtLogin,
                lblSeries, _txtSeries,
                lblNumber, _txtNumber,
                lblPhone, _txtPhone,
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
            if (string.IsNullOrWhiteSpace(_txtFio.Text))
            {
                ShowValidationError("ФИО обязательно для заполнения", _txtFio);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtPosition.Text))
            {
                ShowValidationError("Должность обязательна для заполнения", _txtPosition);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtLogin.Text))
            {
                ShowValidationError("Логин обязателен для заполнения", _txtLogin);
                return false;
            }

            if (!IsLoginUnique())
            {
                ShowValidationError("Этот логин уже используется другим сотрудником", _txtLogin);
                return false;
            }

            if (!IsValidPassportSeries(_txtSeries.Text))
            {
                ShowValidationError("Серия паспорта должна содержать 4 цифры", _txtSeries);
                return false;
            }

            if (!IsValidPassportNumber(_txtNumber.Text))
            {
                ShowValidationError("Номер паспорта должен содержать 6 цифр", _txtNumber);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtPhone.Text))
            {
                ShowValidationError("Телефон обязателен для заполнения", _txtPhone);
                return false;
            }

            if (!IsPassportUnique())
            {
                ShowValidationError("Сотрудник с такими паспортными данными уже существует", _txtSeries);
                return false;
            }

            return true;
        }

        private bool IsValidPassportSeries(string series)
        {
            if (string.IsNullOrWhiteSpace(series) || series.Length != 4)
                return false;

            return Regex.IsMatch(series, @"^\d{4}$");
        }

        private bool IsValidPassportNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number) || number.Length != 6)
                return false;

            return Regex.IsMatch(number, @"^\d{6}$");
        }

        private bool IsLoginUnique()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var query = @"SELECT COUNT(*) FROM Сотрудник 
                            WHERE Логин = @login AND ID_Сотрудника != @id";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());
                command.Parameters.AddWithValue("@id", (object)_employeeId ?? DBNull.Value);

                var count = Convert.ToInt32(command.ExecuteScalar());
                return count == 0;
            }
            catch
            {
                return false;
            }
        }

        private bool IsPassportUnique()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var query = @"SELECT COUNT(*) FROM Сотрудник 
                            WHERE Серия_паспорта = @series 
                              AND Номер_паспорта = @number
                              AND ID_Сотрудника != @id";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@series", _txtSeries.Text.Trim());
                command.Parameters.AddWithValue("@number", _txtNumber.Text.Trim());
                command.Parameters.AddWithValue("@id", (object)_employeeId ?? DBNull.Value);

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
                SaveEmployee();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveEmployee()
        {
            using var connection = Db.GetConnection();
            connection.Open();

            if (_employeeId == null)
            {
                var command = new SqlCommand(
                    @"INSERT INTO Сотрудник 
                      (ФИО, Должность, Логин, Серия_паспорта, Номер_паспорта, Номер_телефона)
                      VALUES (@fio, @position, @login, @series, @number, @phone)", 
                    connection);

                command.Parameters.AddWithValue("@fio", _txtFio.Text.Trim());
                command.Parameters.AddWithValue("@position", _txtPosition.Text.Trim());
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());
                command.Parameters.AddWithValue("@series", _txtSeries.Text.Trim());
                command.Parameters.AddWithValue("@number", _txtNumber.Text.Trim());
                command.Parameters.AddWithValue("@phone", _txtPhone.Text.Trim());

                command.ExecuteNonQuery();
            }
            else
            {
                var command = new SqlCommand(
                    @"UPDATE Сотрудник 
                      SET ФИО = @fio,
                          Должность = @position,
                          Логин = @login,
                          Серия_паспорта = @series,
                          Номер_паспорта = @number,
                          Номер_телефона = @phone
                      WHERE ID_Сотрудника = @id", 
                    connection);

                command.Parameters.AddWithValue("@id", _employeeId);
                command.Parameters.AddWithValue("@fio", _txtFio.Text.Trim());
                command.Parameters.AddWithValue("@position", _txtPosition.Text.Trim());
                command.Parameters.AddWithValue("@login", _txtLogin.Text.Trim());
                command.Parameters.AddWithValue("@series", _txtSeries.Text.Trim());
                command.Parameters.AddWithValue("@number", _txtNumber.Text.Trim());
                command.Parameters.AddWithValue("@phone", _txtPhone.Text.Trim());

                command.ExecuteNonQuery();
            }
        }
    }
}