using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class LoginForm : StyledForm
    {
        private Label lblTitle;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegisterStudent;
        private Button btnRegisterTeacher;

        public LoginForm()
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
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пароль не может быть пустым!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT Id, FirstName, LastName, Role 
                FROM Students 
                WHERE Login = @login AND PasswordHash = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", HashPassword(password));

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                StudentSession.StudentId = (int)reader["Id"];
                                string firstName = reader["FirstName"].ToString();
                                string lastName = reader["LastName"].ToString();
                                string role = reader["Role"].ToString();
                                StudentSession.FullName = $"{firstName} {lastName}";
                                StudentSession.Role = role;

                                if (role == "Teacher")
                                {
                                    this.Hide();
                                    var teacherMenu = new TeacherMenuForm();
                                    teacherMenu.ShowDialog();
                                    this.Show();
                                }
                                else if (role == "Student")
                                {
                                    this.Hide();
                                    var mainMenu = new MainMenuForm();
                                    mainMenu.ShowDialog();
                                    this.Show();
                                }
                                else
                                {
                                    MessageBox.Show("Неизвестная роль!", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе:\n{ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
        private void btnRegisterTeacher_Click(object sender, EventArgs e)
        {
            var teacherRegisterForm = new TeacherRegisterForm();
            teacherRegisterForm.ShowDialog();
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(500, 480);

            lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(160, 50),
                Size = new Size(200, 40)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            Label lblLogin = new Label
            {
                Text = "Логин:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(125, 110),
                Size = new Size(80, 20)
            };
            FormStyler.StyleLabel(lblLogin);
            this.Controls.Add(lblLogin);

            txtLogin = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(250, 30),
                Location = new Point(125, 130),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtLogin);
            this.Controls.Add(txtLogin);

            Label lblPassword = new Label
            {
                Text = "Пароль:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(125, 160),
                Size = new Size(80, 20)
            };
            FormStyler.StyleLabel(lblPassword);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(250, 30),
                Location = new Point(125, 180),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            FormStyler.StyleTextBox(txtPassword);
            this.Controls.Add(txtPassword);

            btnLogin = new Button
            {
                Text = "Войти",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(125, 230)
            };
            FormStyler.StyleButton(btnLogin, Color.FromArgb(0, 123, 255));
            btnLogin.Click += btnLogin_Click;
            this.Controls.Add(btnLogin);

            btnRegisterStudent = new Button
            {
                Text = "Зарегистрироваться как ученик",
                Font = new Font("Segoe UI", 9),
                Size = new Size(250, 30),
                Location = new Point(125, 280)
            };
            FormStyler.StyleButton(btnRegisterStudent, Color.FromArgb(40, 167, 69));
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            this.Controls.Add(btnRegisterStudent);

            btnRegisterTeacher = new Button
            {
                Text = "Зарегистрироваться как учитель",
                Font = new Font("Segoe UI", 9),
                Size = new Size(250, 30),
                Location = new Point(125, 320)
            };
            FormStyler.StyleButton(btnRegisterTeacher, Color.FromArgb(220, 53, 69));
            btnRegisterTeacher.Click += btnRegisterTeacher_Click;
            this.Controls.Add(btnRegisterTeacher);
        }
    }
}