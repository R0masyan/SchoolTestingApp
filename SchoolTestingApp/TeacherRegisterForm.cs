using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class TeacherRegisterForm : StyledForm
    {
        private const string ACCESS_CODE = "TEACHER123";
        private Label lblTitle;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordConfirm;
        private TextBox txtPasswordConfirm;
        private Label lblAccessCode;
        private TextBox txtAccessCode;
        private Button btnRegister;
        private Button btnCancel;
        public TeacherRegisterForm()
        {
            ApplyModernStyle();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string passwordConfirm = txtPasswordConfirm.Text;
            string accessCode = txtAccessCode.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(accessCode))
            {
                MessageBox.Show("Все поля обязательны!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != passwordConfirm)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (accessCode != ACCESS_CODE)
            {
                MessageBox.Show("Неверный код доступа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string checkLoginQuery = "SELECT COUNT(1) FROM Students WHERE Login = @login";
                    using (SqlCommand checkCmd = new SqlCommand(checkLoginQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@login", login);
                        int count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Этот логин уже занят. Выберите другой.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO Students (FirstName, LastName, Login, PasswordHash, Role)
                        VALUES (@firstName, @lastName, @login, @passwordHash, 'Teacher')";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", firstName);
                        cmd.Parameters.AddWithValue("@lastName", lastName);
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@passwordHash", HashPassword(password));
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Регистрация учителя прошла успешно!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(500, 550);

            int formWidth = this.Width;
            int elementWidth = 250;
            int elementHeight = 30;
            int labelHeight = 20;

            int centerX = (formWidth - elementWidth) / 2;

            lblTitle = new Label
            {
                Text = "Регистрация учителя",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(centerX - 20, 30),
                Size = new Size(250, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            lblFirstName = new Label
            {
                Text = "Имя:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 80),
                Size = new Size(80, labelHeight)
            };
            FormStyler.StyleLabel(lblFirstName);
            this.Controls.Add(lblFirstName);

            txtFirstName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 100),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtFirstName);
            this.Controls.Add(txtFirstName);

            lblLastName = new Label
            {
                Text = "Фамилия:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 140),
                Size = new Size(80, labelHeight)
            };
            FormStyler.StyleLabel(lblLastName);
            this.Controls.Add(lblLastName);

            txtLastName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 160),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtLastName);
            this.Controls.Add(txtLastName);

            lblLogin = new Label
            {
                Text = "Логин:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 200),
                Size = new Size(80, labelHeight)
            };
            FormStyler.StyleLabel(lblLogin);
            this.Controls.Add(lblLogin);

            txtLogin = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 220),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtLogin);
            this.Controls.Add(txtLogin);

            lblPassword = new Label
            {
                Text = "Пароль:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 260),
                Size = new Size(80, labelHeight)
            };
            FormStyler.StyleLabel(lblPassword);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 280),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            FormStyler.StyleTextBox(txtPassword);
            this.Controls.Add(txtPassword);

            lblPasswordConfirm = new Label
            {
                Text = "Подтвердите пароль:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 320),
                Size = new Size(150, labelHeight)
            };
            FormStyler.StyleLabel(lblPasswordConfirm);
            this.Controls.Add(lblPasswordConfirm);

            txtPasswordConfirm = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 340),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            FormStyler.StyleTextBox(txtPasswordConfirm);
            this.Controls.Add(txtPasswordConfirm);

            lblAccessCode = new Label
            {
                Text = "Код доступа:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 380),
                Size = new Size(100, labelHeight)
            };
            FormStyler.StyleLabel(lblAccessCode);
            this.Controls.Add(lblAccessCode);

            txtAccessCode = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 400),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtAccessCode);
            this.Controls.Add(txtAccessCode);

            btnRegister = new Button
            {
                Text = "Зарегистрироваться",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, 40),
                Location = new Point(centerX, 450)
            };
            FormStyler.StyleButton(btnRegister, Color.FromArgb(0, 123, 255));
            btnRegister.Click += btnRegister_Click;
            this.Controls.Add(btnRegister);

            btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, 40),
                Location = new Point(centerX, 500)
            };
            FormStyler.StyleButton(btnCancel, Color.FromArgb(220, 53, 69));
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);
        }
    }
}