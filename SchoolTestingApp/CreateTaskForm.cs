using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class CreateTaskForm : StyledForm
    {
        private Label lblTitle;
        private Label lblTaskName;
        private TextBox txtTaskName;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblDueDate;
        private DateTimePicker dtpDueDate;
        private Button btnSave;
        private Button btnCancel;

        public CreateTaskForm()
        {
            ApplyModernStyle();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTaskName.Text.Trim();
            string description = txtDescription.Text.Trim();
            DateTime dueDate = dtpDueDate.Value;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название задания!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dueDate < DateTime.Now)
            {
                MessageBox.Show("Дата сдачи не может быть в прошлом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Tasks (Title, Description, CreatedBy, DueDate)
                        VALUES (@title, @desc, @createdBy, @dueDate)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@desc", description);
                        cmd.Parameters.AddWithValue("@createdBy", StudentSession.StudentId);
                        cmd.Parameters.AddWithValue("@dueDate", dueDate);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Задание успешно создано!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании задания:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(600, 400);
            this.Text = "Создать задание";

            int centerX = (this.Width - 450) / 2;

            // Заголовок
            lblTitle = new Label
            {
                Text = "Создать задание",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(centerX, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            // Название
            lblTaskName = new Label
            {
                Text = "Название:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 70),
                Size = new Size(100, 20)
            };
            FormStyler.StyleLabel(lblTaskName);
            this.Controls.Add(lblTaskName);

            txtTaskName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(450, 30),
                Location = new Point(centerX, 90),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtTaskName);
            this.Controls.Add(txtTaskName);

            // Описание
            lblDescription = new Label
            {
                Text = "Описание:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 130),
                Size = new Size(100, 20)
            };
            FormStyler.StyleLabel(lblDescription);
            this.Controls.Add(lblDescription);

            txtDescription = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(450, 80),
                Location = new Point(centerX, 150),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            FormStyler.StyleTextBox(txtDescription);
            this.Controls.Add(txtDescription);

            // Дата сдачи
            lblDueDate = new Label
            {
                Text = "Дата сдачи:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 240),
                Size = new Size(100, 20)
            };
            FormStyler.StyleLabel(lblDueDate);
            this.Controls.Add(lblDueDate);

            dtpDueDate = new DateTimePicker
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(200, 30),
                Location = new Point(centerX, 260),
                MinDate = DateTime.Now,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            this.Controls.Add(dtpDueDate);

            // Кнопки
            btnSave = new Button
            {
                Text = "Сохранить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(centerX, 310)
            };
            FormStyler.StyleButton(btnSave, Color.FromArgb(0, 123, 255));
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(centerX + 140, 310)
            };
            FormStyler.StyleButton(btnCancel, Color.FromArgb(220, 53, 69));
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);
        }
    }
}