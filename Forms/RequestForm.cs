using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class RequestForm : Form
    {
        private readonly string _login;
        private readonly string _role;
        private readonly int? _requestId;

        private readonly ComboBox _cbConsumer = new ComboBox();
        private readonly ComboBox _cbDevice = new ComboBox();
        private readonly ComboBox _cbStatus = new ComboBox();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();
        
        public RequestForm(string login, string role)
        {
            _login = login;
            _role = role;
            
            InitializeComponent();
            LoadData();
            Text = "Добавить заявку";
        }

        public RequestForm(int id, int consumerId, int deviceId, string status, string login, string role)
        {
            _requestId = id;
            _login = login;
            _role = role;
            
            InitializeComponent();
            LoadData(deviceId);
            
            _cbConsumer.SelectedValue = consumerId;
            _cbDevice.SelectedValue = deviceId;
            _cbStatus.SelectedItem = status;
            
            Text = "Редактировать заявку";
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Заявка";
            ClientSize = new System.Drawing.Size(420, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            
            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            var lblConsumer = new Label { Text = "Потребитель *", Left = 20, Top = 20 };
            _cbConsumer.SetBounds(20, 45, 360, 25);
            _cbConsumer.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblDevice = new Label { Text = "Устройство *", Left = 20, Top = 80 };
            _cbDevice.SetBounds(20, 105, 360, 25);
            _cbDevice.DropDownStyle = ComboBoxStyle.DropDownList;

            var lblStatus = new Label { Text = "Статус *", Left = 20, Top = 140 };
            _cbStatus.SetBounds(20, 165, 360, 25);
            _cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            _btnSave.Text = "Сохранить";
            _btnSave.SetBounds(20, 215, 160, 30);
            _btnSave.Click += OnSaveButtonClick;
            StylePrimaryButton(_btnSave);

            _btnCancel.Text = "Отмена";
            _btnCancel.SetBounds(200, 215, 160, 30);
            _btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            StyleSecondaryButton(_btnCancel);

            Controls.AddRange(new Control[]
            {
                lblConsumer, _cbConsumer,
                lblDevice, _cbDevice,
                lblStatus, _cbStatus,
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

        private void LoadData(int? currentDeviceId = null)
        {
            LoadConsumers();
            LoadDevices(currentDeviceId);
            LoadStatuses();
        }

        private void LoadConsumers()
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                DataTable dataTable = new DataTable();

                if (_role == "Customer")
                {
                    var adapter = new SqlDataAdapter(
                        @"SELECT ID_Потребителя, ФИО
                          FROM Потребитель
                          WHERE Логин = @login", 
                        connection);
                    
                    adapter.SelectCommand.Parameters.AddWithValue("@login", _login);
                    adapter.Fill(dataTable);
                    
                    _cbConsumer.Enabled = false;
                }
                else
                {
                    var adapter = new SqlDataAdapter(
                        @"SELECT ID_Потребителя, ФИО 
                          FROM Потребитель 
                          ORDER BY ФИО", 
                        connection);
                    
                    adapter.Fill(dataTable);
                }

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("Нет доступных потребителей", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _cbConsumer.DataSource = dataTable;
                _cbConsumer.DisplayMember = "ФИО";
                _cbConsumer.ValueMember = "ID_Потребителя";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки потребителей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDevices(int? currentDeviceId = null)
        {
            try
            {
                using var connection = Db.GetConnection();
                connection.Open();

                DataTable dataTable = new DataTable();
                string query;

                if (_role == "Customer")
                {
                    query = @"
                    SELECT u.ID_Устройства, 
                           CONCAT(u.Тип_устройства, ' (', u.Тип_поломки, ')') as Описание
                    FROM vw_MyDevices u
                    WHERE NOT EXISTS (
                        SELECT 1 FROM Заявка z
                        WHERE z.ID_Устройства = u.ID_Устройства
                        AND z.Статус NOT IN ('Завершено', 'Отказано')
                    )
                    OR u.ID_Устройства = @currentId
                    ORDER BY u.Тип_устройства";
                }
                else
                {
                    query = @"
                    SELECT u.ID_Устройства, 
                           CONCAT(u.Тип_устройства, ' (', u.Тип_поломки, ')') as Описание
                    FROM Устройство u
                    WHERE NOT EXISTS (
                        SELECT 1 FROM Заявка z
                        WHERE z.ID_Устройства = u.ID_Устройства
                        AND z.Статус NOT IN ('Завершено', 'Отказано')
                    )
                    OR u.ID_Устройства = @currentId
                    ORDER BY u.Тип_устройства";
                }

                var adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@currentId", 
                    currentDeviceId.HasValue ? (object)currentDeviceId.Value : DBNull.Value);
                
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show("Нет доступных устройств", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _cbDevice.DataSource = dataTable;
                _cbDevice.DisplayMember = "Описание";
                _cbDevice.ValueMember = "ID_Устройства";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки устройств: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStatuses()
        {
            _cbStatus.Items.AddRange(new[]
            {
                "На рассмотрении",
                "В процессе",
                "Отказано",
                "Завершено"
            });
            
            if (_role == "Customer")
            {
                _cbStatus.SelectedIndex = 0;
                _cbStatus.Enabled = false;
            }
            else
            {
                _cbStatus.SelectedIndex = 0;
            }
        }

        private bool ValidateForm()
        {
            if (_cbConsumer.SelectedValue == null)
            {
                ShowValidationError("Выберите потребителя", _cbConsumer);
                return false;
            }

            if (_cbDevice.SelectedValue == null)
            {
                ShowValidationError("Выберите устройство", _cbDevice);
                return false;
            }

            if (_cbStatus.SelectedItem == null)
            {
                ShowValidationError("Выберите статус", _cbStatus);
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
                SaveRequest();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRequest()
        {
            using var connection = Db.GetConnection();
            connection.Open();

            if (_requestId == null)
            {
                var command = new SqlCommand(
                    @"INSERT INTO Заявка (ID_Потребителя, ID_Устройства, Статус)
                      VALUES (@consumerId, @deviceId, @status)", 
                    connection);

                command.Parameters.AddWithValue("@consumerId", _cbConsumer.SelectedValue);
                command.Parameters.AddWithValue("@deviceId", _cbDevice.SelectedValue);
                command.Parameters.AddWithValue("@status", _cbStatus.SelectedItem.ToString());

                command.ExecuteNonQuery();
            }
            else
            {
                var command = new SqlCommand(
                    @"UPDATE Заявка 
                      SET ID_Потребителя = @consumerId,
                          ID_Устройства = @deviceId,
                          Статус = @status
                      WHERE ID_Заявки = @id", 
                    connection);

                command.Parameters.AddWithValue("@id", _requestId);
                command.Parameters.AddWithValue("@consumerId", _cbConsumer.SelectedValue);
                command.Parameters.AddWithValue("@deviceId", _cbDevice.SelectedValue);
                command.Parameters.AddWithValue("@status", _cbStatus.SelectedItem.ToString());

                command.ExecuteNonQuery();
            }
        }
    }
}