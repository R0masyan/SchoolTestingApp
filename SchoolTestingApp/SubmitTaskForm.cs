using System;
using System.Data.SqlClient;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class SubmitTaskForm : StyledForm
    {
        private Label lblTitle;
        private Label lblSelectTask;
        private ComboBox cmbTasks;
        private Label lblSelectFile;
        private Button btnBrowse;
        private Label lblSelectedFile;
        private Label lblComment;
        private TextBox txtComment;
        private Button btnSubmit;
        private Button btnCancel;

        private string selectedFilePath = string.Empty;

        public SubmitTaskForm()
        {
            ApplyModernStyle();
            LoadTasks();
        }

        private void LoadTasks()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Id, Title, DueDate
                        FROM Tasks
                        WHERE DueDate >= GETDATE()
                        AND Id NOT IN (
                            SELECT TaskId 
                            FROM Submissions 
                            WHERE StudentId = @studentId
                        )
                        ORDER BY DueDate";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", StudentSession.StudentId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbTasks.Items.Clear();
                            while (reader.Read())
                            {
                                var task = new
                                {
                                    Id = (int)reader["Id"],
                                    Title = reader["Title"].ToString(),
                                    DueDate = ((DateTime)reader["DueDate"]).ToString("dd.MM.yyyy")
                                };
                                cmbTasks.Items.Add(task);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заданий:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения и документы (*.jpg;*.jpeg;*.png;*.pdf;*.docx)|*.jpg;*.jpeg;*.png;*.pdf;*.docx";
                ofd.Title = "Выберите файл с ответом";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    lblSelectedFile.Text = Path.GetFileName(selectedFilePath);
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbTasks.SelectedItem == null)
            {
                MessageBox.Show("Выберите задание!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Выберите файл с ответом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedTask = cmbTasks.SelectedItem;
            int taskId = (int)selectedTask.GetType().GetProperty("Id").GetValue(selectedTask);

            try
            {
                // Создаём папку Uploads, если её нет
                string uploadDir = Path.Combine(Application.StartupPath, "Uploads");
                Directory.CreateDirectory(uploadDir);

                // Генерируем уникальное имя файла
                string fileName = Path.GetFileName(selectedFilePath);
                string uniqueFileName = $"{Guid.NewGuid()}_{fileName}";
                string destPath = Path.Combine(uploadDir, uniqueFileName);

                // Копируем файл
                File.Copy(selectedFilePath, destPath);

                // Сохраняем в БД
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Создаём Submission
                            string subQuery = @"
                                INSERT INTO Submissions (TaskId, StudentId, Comment)
                                VALUES (@taskId, @studentId, @comment);
                                SELECT SCOPE_IDENTITY();";

                            int submissionId;
                            using (SqlCommand cmd = new SqlCommand(subQuery, conn, tr))
                            {
                                cmd.Parameters.AddWithValue("@taskId", taskId);
                                cmd.Parameters.AddWithValue("@studentId", StudentSession.StudentId);
                                cmd.Parameters.AddWithValue("@comment", txtComment.Text.Trim());
                                submissionId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Создаём File
                            string fileQuery = @"
                                INSERT INTO Files (SubmissionId, FileName, FilePath, FileSize)
                                VALUES (@subId, @fileName, @filePath, @fileSize)";

                            using (SqlCommand cmd = new SqlCommand(fileQuery, conn, tr))
                            {
                                cmd.Parameters.AddWithValue("@subId", submissionId);
                                cmd.Parameters.AddWithValue("@fileName", fileName);
                                cmd.Parameters.AddWithValue("@filePath", destPath);
                                cmd.Parameters.AddWithValue("@fileSize", new FileInfo(destPath).Length);
                                cmd.ExecuteNonQuery();
                            }

                            tr.Commit();
                        }
                        catch
                        {
                            tr.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Задание успешно сдано!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сдаче задания:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(600, 450);
            this.Text = "Сдать задание";

            int centerX = (this.Width - 450) / 2;

            lblTitle = new Label
            {
                Text = "Сдать задание",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(centerX, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            lblSelectTask = new Label
            {
                Text = "Выберите задание:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 70),
                Size = new Size(150, 20)
            };
            FormStyler.StyleLabel(lblSelectTask);
            this.Controls.Add(lblSelectTask);

            cmbTasks = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(450, 30),
                Location = new Point(centerX, 90),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Title"
            };
            this.Controls.Add(cmbTasks);

            lblSelectFile = new Label
            {
                Text = "Выберите файл с ответом:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 130),
                Size = new Size(200, 20)
            };
            FormStyler.StyleLabel(lblSelectFile);
            this.Controls.Add(lblSelectFile);

            btnBrowse = new Button
            {
                Text = "Обзор...",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(100, 30),
                Location = new Point(centerX, 150)
            };
            FormStyler.StyleButton(btnBrowse, Color.FromArgb(40, 167, 69));
            btnBrowse.Click += btnBrowse_Click;
            this.Controls.Add(btnBrowse);

            lblSelectedFile = new Label
            {
                Text = "Файл не выбран",
                Font = new Font("Segoe UI", 9),
                Location = new Point(centerX + 110, 155),
                Size = new Size(300, 20),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblSelectedFile);

            lblComment = new Label
            {
                Text = "Комментарий (опционально):",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 190),
                Size = new Size(200, 20)
            };
            FormStyler.StyleLabel(lblComment);
            this.Controls.Add(lblComment);

            txtComment = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(450, 80),
                Location = new Point(centerX, 210),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            FormStyler.StyleTextBox(txtComment);
            this.Controls.Add(txtComment);

            btnSubmit = new Button
            {
                Text = "Сдать",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(centerX, 310)
            };
            FormStyler.StyleButton(btnSubmit, Color.FromArgb(0, 123, 255));
            btnSubmit.Click += btnSubmit_Click;
            this.Controls.Add(btnSubmit);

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