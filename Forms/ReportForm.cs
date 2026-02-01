using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class ReportForm : Form
    {
        private readonly string _login;
        private readonly string _role;
        private int _employeeId;
        private bool _dataValid = true;
        
        private readonly ComboBox _cbRequest = new ComboBox();
        private readonly ComboBox _cbEmployee = new ComboBox(); 
        private readonly TextBox _txtType = new TextBox();
        private readonly NumericUpDown _numCost = new NumericUpDown();
        private readonly TextBox _txtWork = new TextBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();
        private readonly Label _lblEmployee = new Label(); 

        public ReportForm(string login, string role) 
        {
            _login = login;
            _role = role;
            
            InitializeComponent();
            
            if (!LoadData())
            {
                _dataValid = false;
                return;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            
            if (!_dataValid)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Создать отчёт";
            ClientSize = new System.Drawing.Size(420, 410);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            var lblRequest = new Label { Text = "Заявка *", Left = 20, Top = 20 };
            _cbRequest.SetBounds(20, 45, 360, 25);
            _cbRequest.DropDownStyle = ComboBoxStyle.DropDownList;

            _lblEmployee.Text = "Сотрудник *";
            _lblEmployee.Left = 20;
            _lblEmployee.Top = 80;
            
            _cbEmployee.SetBounds(20, 105, 360, 25);
            _cbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            _cbEmployee.Visible = false; 

            var lblType = new Label { Text = "Вид ремонта *", Left = 20, Top = 140 };
            _txtType.SetBounds(20, 165, 360, 25);
            _txtType.MaxLength = 100;

            var lblCost = new Label { Text = "Стоимость ремонта (руб.)", Left = 20, Top = 200 };
            _numCost.SetBounds(20, 225, 360, 25);
            _numCost.Minimum = 0;
            _numCost.Maximum = 1000000;
            _numCost.Value = 1000;
            _numCost.DecimalPlaces = 0;

            var lblWork = new Label { Text = "Проделанная работа *", Left = 20, Top = 260 };
            _txtWork.SetBounds(20, 285, 360, 80);
            _txtWork.Multiline = true;
            _txtWork.ScrollBars = ScrollBars.Vertical;
            _txtWork.MaxLength = 1000;

            _btnSave.Text = "Сохранить отчёт";
            _btnSave.SetBounds(20, 370, 160, 30);
            _btnSave.Click += OnSaveButtonClick;
            StylePrimaryButton(_btnSave);

            _btnCancel.Text = "Отмена";
            _btnCancel.SetBounds(200, 370, 160, 30);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            StyleSecondaryButton(_btnCancel);

            Controls.AddRange(new Control[]
            {
                lblRequest, _cbRequest,
                _lblEmployee, _cbEmployee,
                lblType, _txtType,
                lblCost, _numCost,
                lblWork, _txtWork,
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
        
        private bool LoadData()
        {
            if (!LoadEmployeeData())
                return false;

            if (!LoadRequests())
                return false;

            return true;
        }

        private bool LoadEmployeeData()
        {
            try
            {
                if (_role == "SystemAdministrator")
                {
                    using var connection = Db.GetConnection();
                    connection.Open();

                    var adapter = new SqlDataAdapter(
                        "SELECT ID_Сотрудника, ФИО FROM Сотрудник ORDER BY ФИО", 
                        connection);

                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("В системе нет сотрудников", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }

                    _cbEmployee.DataSource = dataTable;
                    _cbEmployee.DisplayMember = "ФИО";
                    _cbEmployee.ValueMember = "ID_Сотрудника";
                    _cbEmployee.Visible = true;
                    _lblEmployee.Text = "Сотрудник *";
                }
                else if (_role == "ServiceTechnician")
                {
                    using var connection = Db.GetConnection();
                    connection.Open();

                    var command = new SqlCommand(
                        "SELECT ID_Сотрудника, ФИО FROM Сотрудник WHERE Логин = @login", 
                        connection);
                    command.Parameters.AddWithValue("@login", _login);

                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        _employeeId = reader.GetInt32(0);
                        string employeeName = reader.GetString(1);
                        
                        _cbEmployee.Visible = false;
                        _lblEmployee.Text = $"Сотрудник: {employeeName}";
                    }
                    else
                    {
                        MessageBox.Show("Сотрудник не найден. Убедитесь, что вы вошли под учетной записью сотрудника.", 
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("Недостаточно прав для создания отчёта", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных сотрудника: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool LoadRequests()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                var adapter = new SqlDataAdapter(
                    @"SELECT z.ID_Заявки, 
                             CONCAT('Заявка №', z.ID_Заявки, ' - ', u.Тип_устройства) as Описание
                      FROM Заявка z
                      INNER JOIN Устройство u ON z.ID_Устройства = u.ID_Устройства
                      LEFT JOIN Отчёт o ON o.ID_Заявки = z.ID_Заявки
                      WHERE z.Статус = 'Завершено'
                        AND o.ID_Заявки IS NULL
                      ORDER BY z.ID_Заявки", 
                    connection);

                var dataTable = new DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("Нет завершённых заявок без отчёта", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                _cbRequest.DataSource = dataTable;
                _cbRequest.DisplayMember = "Описание";
                _cbRequest.ValueMember = "ID_Заявки";
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        
        private bool ValidateForm()
        {
            if (_cbRequest.SelectedValue == null)
            {
                ShowValidationError("Выберите заявку", _cbRequest);
                return false;
            }

            if (_role == "SystemAdministrator" && _cbEmployee.SelectedValue == null)
            {
                ShowValidationError("Выберите сотрудника", _cbEmployee);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtType.Text))
            {
                ShowValidationError("Вид ремонта обязателен для заполнения", _txtType);
                return false;
            }

            if (_numCost.Value <= 0)
            {
                ShowValidationError("Стоимость должна быть больше 0", _numCost);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_txtWork.Text))
            {
                ShowValidationError("Опишите проделанную работу", _txtWork);
                return false;
            }

            if (_txtWork.Text.Length < 10)
            {
                ShowValidationError("Описание работы должно быть более подробным", _txtWork);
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
                SaveReport();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveReport()
        {
            int selectedEmployeeId;
            if (_role == "SystemAdministrator")
            {
                selectedEmployeeId = Convert.ToInt32(_cbEmployee.SelectedValue);
            }
            else 
            {
                selectedEmployeeId = _employeeId;
            }

            using var connection = Db.GetConnection();
            connection.Open();

            var command = new SqlCommand(
                @"INSERT INTO Отчёт 
                  (ID_Заявки, ID_Сотрудника, Вид_ремонта, Стоимость_ремонта, Проделанная_работа)
                  VALUES (@requestId, @employeeId, @type, @cost, @work)", 
                connection);

            command.Parameters.AddWithValue("@requestId", _cbRequest.SelectedValue);
            command.Parameters.AddWithValue("@employeeId", selectedEmployeeId);
            command.Parameters.AddWithValue("@type", _txtType.Text.Trim());
            command.Parameters.AddWithValue("@cost", (int)_numCost.Value);
            command.Parameters.AddWithValue("@work", _txtWork.Text.Trim());

            command.ExecuteNonQuery();
        }
    }
}