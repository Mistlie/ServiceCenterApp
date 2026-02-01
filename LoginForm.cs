using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ServiceCenterApp.Data;

namespace ServiceCenterApp.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox _txtLogin = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Button _btnLogin = new Button();
        private readonly Button _btnExit = new Button();
        private readonly Label _lblLogin = new Label();
        private readonly Label _lblPassword = new Label();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Авторизация";
            ClientSize = new System.Drawing.Size(360, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _lblLogin.Text = "Логин";
            _lblLogin.Location = new System.Drawing.Point(20, 20);
            _lblLogin.Size = new System.Drawing.Size(300, 20);

            _txtLogin.Location = new System.Drawing.Point(20, 40);
            _txtLogin.Size = new System.Drawing.Size(300, 25);

            _lblPassword.Text = "Пароль";
            _lblPassword.Location = new System.Drawing.Point(20, 75);
            _lblPassword.Size = new System.Drawing.Size(300, 20);

            _txtPassword.Location = new System.Drawing.Point(20, 95);
            _txtPassword.Size = new System.Drawing.Size(300, 25);
            _txtPassword.PasswordChar = '*';

            _btnLogin.Text = "Войти";
            _btnLogin.Size = new System.Drawing.Size(130, 30);
            _btnLogin.Location = new System.Drawing.Point(20, 140);
            _btnLogin.Click += BtnLogin_Click;

            _btnExit.Text = "Выход";
            _btnExit.Size = new System.Drawing.Size(130, 30);
            _btnExit.Location = new System.Drawing.Point(190, 140);
            _btnExit.Click += (s, e) => Application.Exit();

            Controls.AddRange(new Control[]
            {
                _lblLogin, _txtLogin,
                _lblPassword, _txtPassword,
                _btnLogin, _btnExit
            });

            ResumeLayout(false);
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = _txtLogin.Text.Trim();
            string password = _txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db.SetConnection(login, password);

                using (var conn = Db.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"
                        SELECT r.name
                        FROM sys.database_role_members drm
                        JOIN sys.database_principals r 
                          ON drm.role_principal_id = r.principal_id
                        JOIN sys.database_principals u 
                          ON drm.member_principal_id = u.principal_id
                        WHERE u.name = USER_NAME()";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        var result = await cmd.ExecuteScalarAsync();

                        if (result == null)
                        {
                            MessageBox.Show("Роль пользователя не определена", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        string role = result.ToString()!;
                        
                        var mainForm = new MainForm(login, role);
                        Hide();

                        mainForm.FormClosed += (s, args) => Close();
                        mainForm.Show();
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 18456)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}