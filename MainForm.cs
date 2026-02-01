using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class MainForm : Form
    {
        private readonly string _login;
        private readonly string _role;
        private string _currentTable = string.Empty;

        private readonly Panel _menuPanel = new Panel();
        private readonly Panel _contentPanel = new Panel();
        private readonly Panel _headerPanel = new Panel();
        private readonly Panel _bottomPanel = new Panel();
        
        private readonly Label _lblTitle = new Label();
        private readonly Label _lblDescription = new Label();
        private readonly Label _lblUserInfo = new Label();
        private readonly DataGridView _grid = new DataGridView();
        
        private readonly TextBox _txtSearch = new TextBox();
        private readonly Button _btnAdd = new Button();
        private readonly Button _btnEdit = new Button();
        private readonly Button _btnDelete = new Button();
        
        private Button _activeMenuButton = null;

        private const string QueryConsumers = "SELECT * FROM Потребитель";
        private const string QueryDevices = "SELECT * FROM Устройство";
        private const string QueryRequests = "SELECT * FROM Заявка";
        private const string QueryEmployees = "SELECT * FROM Сотрудник";
        private const string QueryReports = "SELECT * FROM Отчёт";
        private const string QueryMyRequests = "SELECT * FROM vw_MyRequests";
        private const string QueryMyDevices = "SELECT * FROM vw_MyDevices";

        private static readonly Dictionary<string, List<string>> MenuByRole = new()
        {
            ["SystemAdministrator"] = new List<string>
            {
                "Потребители", "Устройства", "Заявки", "Сотрудники", "Отчёты"
            },
            ["ServiceTechnician"] = new List<string>
            {
                "Устройства", "Заявки", "Отчёты"
            },
            ["Customer"] = new List<string>
            {
                "Мои заявки", "Мои устройства"
            }
        };

        private static readonly Dictionary<string, string> TableNames = new()
        {
            ["Потребители"] = "Потребитель",
            ["Устройства"] = "Устройство",
            ["Заявки"] = "Заявка",
            ["Сотрудники"] = "Сотрудник",
            ["Отчёты"] = "Отчёт"
        };

        public MainForm(string login, string role)
        {
            _login = login;
            _role = role;

            InitializeComponent();
            BuildMenuByRole();
            HideCrudButtons();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Сервисный центр";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            _menuPanel.Dock = DockStyle.Left;
            _menuPanel.Width = 220;
            _menuPanel.BackColor = Color.FromArgb(45, 45, 48);

            _lblUserInfo.Text = $"{_login} ({_role})";
            _lblUserInfo.ForeColor = Color.Gainsboro;
            _lblUserInfo.Dock = DockStyle.Bottom;
            _lblUserInfo.Height = 40;
            _lblUserInfo.TextAlign = ContentAlignment.MiddleCenter;
            _lblUserInfo.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            _menuPanel.Controls.Add(_lblUserInfo);

            _headerPanel.Dock = DockStyle.Top;
            _headerPanel.Height = 80;
            _headerPanel.Padding = new Padding(20, 10, 20, 10);
            _headerPanel.BackColor = Color.White;

            _lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            _lblTitle.Dock = DockStyle.Top;
            _lblTitle.Height = 35;
            _lblTitle.ForeColor = Color.FromArgb(0, 122, 204);

            _lblDescription.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            _lblDescription.ForeColor = Color.DimGray;
            _lblDescription.Dock = DockStyle.Top;
            _lblDescription.Height = 25;

            _headerPanel.Controls.Add(_lblDescription);
            _headerPanel.Controls.Add(_lblTitle);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToOrderColumns = false;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.RowHeadersVisible = false;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            _bottomPanel.Dock = DockStyle.Bottom;
            _bottomPanel.Height = 60;
            _bottomPanel.BackColor = Color.White;
            _bottomPanel.BorderStyle = BorderStyle.FixedSingle;

            _txtSearch.SetBounds(20, 15, 350, 30);
            _txtSearch.PlaceholderText = "Поиск по текстовым полям...";
            _txtSearch.TextChanged += OnSearchTextChanged;

            _btnAdd.SetBounds(400, 12, 120, 32);
            _btnEdit.SetBounds(530, 12, 120, 32);
            _btnDelete.SetBounds(660, 12, 120, 32);

            _btnAdd.Text = "Добавить";
            _btnEdit.Text = "Редактировать";
            _btnDelete.Text = "Удалить";

            _btnAdd.Click += OnAddButtonClick;
            _btnEdit.Click += OnEditButtonClick;
            _btnDelete.Click += OnDeleteButtonClick;

            StyleButton(_btnAdd);
            StyleButton(_btnEdit);
            StyleButton(_btnDelete);

            _bottomPanel.Controls.AddRange(new Control[]
            {
                _txtSearch, _btnAdd, _btnEdit, _btnDelete
            });

            _contentPanel.Dock = DockStyle.Fill;
            _contentPanel.BackColor = Color.White;
            _contentPanel.Controls.Add(_grid);
            _contentPanel.Controls.Add(_bottomPanel);
            _contentPanel.Controls.Add(_headerPanel);

            Controls.Add(_contentPanel);
            Controls.Add(_menuPanel);

            ResumeLayout(false);
        }

        private void StyleButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(0, 122, 204);
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.Font = new Font("Segoe UI", 9, FontStyle.Regular);
        }

        private void BuildMenuByRole()
        {
            if (!MenuByRole.TryGetValue(_role, out var menuItems))
                return;

            int top = 20;
            foreach (string item in menuItems)
            {
                var button = CreateMenuButton(item, top);
                _menuPanel.Controls.Add(button);
                top += 50;
            }
        }

        private Button CreateMenuButton(string text, int top)
        {
            var button = new Button
            {
                Text = text,
                Width = 200,
                Height = 45,
                Left = 10,
                Top = top,
                BackColor = Color.FromArgb(63, 63, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Tag = text
            };
            
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 77);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 80, 87);

            button.Click += (sender, e) =>
            {
                SetActiveMenuButton((Button)sender);
                LoadTable(text);
            };

            return button;
        }

        private void SetActiveMenuButton(Button button)
        {
            if (_activeMenuButton != null)
            {
                _activeMenuButton.BackColor = Color.FromArgb(63, 63, 70);
                _activeMenuButton.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            }

            _activeMenuButton = button;
            button.BackColor = Color.FromArgb(0, 122, 204);
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadTable(string table)
        {
            _currentTable = table;
            UpdateHeader(table);
            ApplyRolePermissions();
            
            try
            {
                string query = GetQueryForTable(table);
                if (!string.IsNullOrEmpty(query))
                {
                    LoadDataAsync(query);
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки данных", ex.Message);
            }
        }

        private string GetQueryForTable(string table)
        {
            return table switch
            {
                "Потребители" => QueryConsumers,
                "Устройства" => QueryDevices,
                "Заявки" => QueryRequests,
                "Сотрудники" => QueryEmployees,
                "Отчёты" => QueryReports,
                "Мои заявки" => QueryMyRequests,
                "Мои устройства" => QueryMyDevices,
                _ => string.Empty
            };
        }

        private void UpdateHeader(string table)
        {
            _lblTitle.Text = table;
            _lblDescription.Text = GetDescriptionForTable(table);
        }

        private string GetDescriptionForTable(string table)
        {
            return table switch
            {
                "Потребители" => "Управление клиентами сервисного центра",
                "Устройства" => "Информация об обслуживаемых устройствах",
                "Заявки" => "Заявки на ремонт и обслуживание",
                "Сотрудники" => "Персонал сервисного центра",
                "Отчёты" => "Отчёты о выполненных работах",
                "Мои заявки" => "Ваши заявки на ремонт",
                "Мои устройства" => "Ваши устройства на обслуживании",
                _ => "Данные выбранного раздела"
            };
        }

        private async void LoadDataAsync(string query)
        {
            try
            {
                using var conn = Db.GetConnection();
                await conn.OpenAsync();

                using var adapter = new SqlDataAdapter(query, conn);
                var dataTable = new DataTable();
                
                await Task.Run(() => adapter.Fill(dataTable));
                
                this.Invoke((MethodInvoker)delegate
                {
                    _grid.DataSource = dataTable;
                    ClearSearch();
                    FormatDataGridView();
                });
            }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    ShowError("Ошибка загрузки данных", ex.Message);
                });
            }
        }

        private void FormatDataGridView()
        {
            if (_grid.Columns.Count == 0)
                return;

            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn column in _grid.Columns)
            {
                column.HeaderCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                
                column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                
                if (_currentTable == "Отчёты")
                {
                    if (column.HeaderText.Contains("Проделанная"))
                    {
                        column.FillWeight = 30;
                    }
                    else if (column.HeaderText.Contains("Стоимость"))
                    {
                        column.FillWeight = 15;
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    else
                    {
                        column.FillWeight = (100 - 30 - 15) / (float)(_grid.Columns.Count - 2);
                    }
                }
                else
                {
                    column.FillWeight = 100f / _grid.Columns.Count;
                }
            }
            
            if (_currentTable == "Отчёты")
            {
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Value != null && cell.Value.ToString().Length > 100)
                        {
                            string text = cell.Value.ToString();
                            cell.Value = text.Substring(0, 100) + "...";
                            cell.ToolTipText = text; 
                        }
                    }
                }
            }
            
            _grid.Refresh();
        }

        private void HideColumnIfExists(string columnName)
        {
            if (_grid.Columns.Contains(columnName))
            {
                _grid.Columns[columnName].Visible = false;
            }
        }

        private void SetColumnWeight(string columnName, float weight)
        {
            if (_grid.Columns.Contains(columnName))
            {
                _grid.Columns[columnName].FillWeight = weight;
            }
        }

        private void HideCrudButtons()
        {
            _btnAdd.Visible = false;
            _btnEdit.Visible = false;
            _btnDelete.Visible = false;
        }

        private void ApplyRolePermissions()
        {
            HideCrudButtons();

            switch (_role)
            {
                case "SystemAdministrator":
                    _btnAdd.Visible = _btnEdit.Visible = _btnDelete.Visible = true;
                    break;

                case "ServiceTechnician":
                    if (_currentTable == "Отчёты")
                        _btnAdd.Visible = true;
                    if (_currentTable == "Заявки")
                        _btnEdit.Visible = true;
                    break;

                case "Customer":
                    break;

                default:
                    HideCrudButtons();
                    break;
            }
        }

        private void OnAddButtonClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentTable))
                return;

            var form = CreateAddForm();
            if (form != null && !form.IsDisposed)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadTable(_currentTable);
                }
            }
        }

        private Form CreateAddForm()
        {
            return _currentTable switch
            {
                "Потребители" => new ConsumerForm(),
                "Устройства" => new DeviceForm(),
                "Заявки" => new RequestForm(_login, _role),
                "Сотрудники" => new EmployeeForm(),
                "Отчёты" => new ReportForm(_login, _role), 
                _ => null
            };
        }

        private void OnEditButtonClick(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0)
            {
                ShowWarning("Выберите запись для редактирования");
                return;
            }

            var row = _grid.SelectedRows[0];
            var form = CreateEditForm(row);

            if (form != null && form.ShowDialog() == DialogResult.OK)
            {
                LoadTable(_currentTable);
            }
        }

        private Form CreateEditForm(DataGridViewRow row)
        {
            if (row.Cells.Count == 0)
                return null;

            int id = Convert.ToInt32(row.Cells[0].Value);

            return _currentTable switch
            {
                "Потребители" => new ConsumerForm(
                    id,
                    row.Cells[1].Value?.ToString() ?? string.Empty,
                    row.Cells[2].Value?.ToString() ?? string.Empty,
                    row.Cells[3].Value?.ToString()
                ),

                "Устройства" => new DeviceForm(
                    id,
                    row.Cells[1].Value?.ToString() ?? string.Empty,
                    row.Cells[2].Value?.ToString() ?? string.Empty,
                    Convert.ToInt32(row.Cells[3].Value),
                    row.Cells[4].Value?.ToString()
                ),

                "Заявки" => new RequestForm(
                    id,
                    Convert.ToInt32(row.Cells[1].Value),
                    Convert.ToInt32(row.Cells[2].Value),
                    row.Cells[3].Value?.ToString() ?? string.Empty,
                    _login,
                    _role
                ),

                "Сотрудники" => new EmployeeForm(
                    id,
                    row.Cells[3].Value?.ToString() ?? string.Empty, 
                    row.Cells[1].Value?.ToString() ?? string.Empty, 
                    row.Cells[2].Value?.ToString() ?? string.Empty, 
                    row.Cells[4].Value?.ToString() ?? string.Empty, 
                    row.Cells[5].Value?.ToString() ?? string.Empty, 
                    row.Cells[6].Value?.ToString() ?? string.Empty  
                ),

                _ => null
            };
        }

        private void OnDeleteButtonClick(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0)
            {
                ShowWarning("Выберите запись для удаления");
                return;
            }

            var row = _grid.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells[0].Value);

            if (HasRelatedRecords(id))
            {
                ShowWarning("Удаление невозможно: есть связанные записи");
                return;
            }

            if (!ConfirmDelete())
                return;

            DeleteRecord(id);
        }

        private bool HasRelatedRecords(int id)
        {
            try
            {
                using var conn = Db.GetConnection();
                conn.Open();

                var query = GetCheckRelatedRecordsQuery();
                if (string.IsNullOrEmpty(query))
                    return false;

                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка проверки связанных записей", ex.Message);
                return true; 
            }
        }

        private string GetCheckRelatedRecordsQuery()
        {
            return _currentTable switch
            {
                "Потребители" => "SELECT COUNT(*) FROM Заявка WHERE ID_Потребителя = @id",
                "Устройства" => "SELECT COUNT(*) FROM Заявка WHERE ID_Устройства = @id",
                "Сотрудники" => "SELECT COUNT(*) FROM Отчёт WHERE ID_Сотрудника = @id",
                "Заявки" => "SELECT COUNT(*) FROM Отчёт WHERE ID_Заявки = @id",
                _ => string.Empty
            };
        }

        private bool ConfirmDelete()
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            return result == DialogResult.Yes;
        }

        private void DeleteRecord(int id)
        {
            try
            {
                var tableInfo = GetTableInfo(_currentTable);
                if (tableInfo.TableName == null || tableInfo.IdColumnName == null)
                {
                    ShowWarning("Не удалось определить таблицу для удаления");
                    return;
                }

                using var conn = Db.GetConnection();
                conn.Open();

                var query = $"DELETE FROM {tableInfo.TableName} WHERE {tableInfo.IdColumnName} = @id";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    ShowInfo("Запись успешно удалена");
                    LoadTable(_currentTable);
                }
                else
                {
                    ShowWarning("Запись не найдена или уже удалена");
                }
            }
            catch (Exception ex)
            {
                ShowError("Ошибка удаления записи", ex.Message);
            }
        }

        private struct TableInfo
        {
            public string TableName { get; set; }
            public string IdColumnName { get; set; }
        }

        private TableInfo GetTableInfo(string tableDisplayName)
        {
            return tableDisplayName switch
            {
                "Потребители" => new TableInfo { TableName = "Потребитель", IdColumnName = "ID_Потребителя" },
                "Устройства" => new TableInfo { TableName = "Устройство", IdColumnName = "ID_Устройства" },
                "Заявки" => new TableInfo { TableName = "Заявка", IdColumnName = "ID_Заявки" },
                "Сотрудники" => new TableInfo { TableName = "Сотрудник", IdColumnName = "ID_Сотрудника" },
                "Отчёты" => new TableInfo { TableName = "Отчёт", IdColumnName = "ID_Отчёта" },
                _ => new TableInfo()
            };
        }

        private void OnSearchTextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (_grid.DataSource is not DataTable dataTable)
                return;

            if (string.IsNullOrWhiteSpace(_txtSearch.Text))
            {
                dataTable.DefaultView.RowFilter = string.Empty;
                return;
            }

            var searchText = _txtSearch.Text.Trim();
            var filterConditions = new List<string>();

            foreach (DataColumn column in dataTable.Columns)
            {
                if (column.DataType == typeof(string))
                {
                    filterConditions.Add($"CONVERT([{column.ColumnName}], System.String) LIKE '%{EscapeSearchText(searchText)}%'");
                }
            }

            if (filterConditions.Count > 0)
            {
                dataTable.DefaultView.RowFilter = string.Join(" OR ", filterConditions);
            }
        }

        private string EscapeSearchText(string text)
        {
            return text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]");
        }

        private void ClearSearch()
        {
            _txtSearch.Clear();
            if (_grid.DataSource is DataTable dataTable)
            {
                dataTable.DefaultView.RowFilter = string.Empty;
            }
        }

        private void ShowError(string title, string message)
        {
            MessageBox.Show(message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}