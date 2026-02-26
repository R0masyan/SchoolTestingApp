using DocumentFormat.OpenXml.Office.Word;
using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class ReviewTasksForm : StyledForm
    {
        private Label lblTitle;
        private Label lblSelectTask;
        private ComboBox cmbTasks;
        private DataGridView dgvSubmissions;
        private Label lblComment;
        private TextBox txtComment;
        private Label lblGrade;
        private ComboBox cmbGrade;
        private Button btnSetGrade;
        private Button btnCancel;

        public ReviewTasksForm()
        {
            ApplyModernStyle();
            LoadTeacherTasks();
        }

        private void LoadTeacherTasks()
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Id, Title
                        FROM Tasks
                        WHERE CreatedBy = @teacherId
                        ORDER BY DueDate DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@teacherId", StudentSession.StudentId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbTasks.Items.Clear();
                            while (reader.Read())
                            {
                                var task = new
                                {
                                    Id = (int)reader["Id"],
                                    Title = reader["Title"].ToString()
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

        private void LoadSubmissions(int taskId)
        {
            try
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    s.Id AS SubmissionId,
                    st.FirstName + ' ' + st.LastName AS Student,
                    f.FileName,
                    f.FilePath,
                    ISNULL(s.Grade, 0) AS Grade,
                    ISNULL(s.Comment, '') AS Comment
                FROM Submissions s
                JOIN Students st ON s.StudentId = st.Id
                LEFT JOIN Files f ON s.Id = f.SubmissionId
                WHERE s.TaskId = @taskId
                ORDER BY s.SubmittedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@taskId", taskId);
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            var table = new System.Data.DataTable();
                            adapter.Fill(table);

                            // Добавляем колонку "Открыть файл"
                            if (!table.Columns.Contains("OpenFile"))
                                table.Columns.Add("OpenFile", typeof(string));

                            // Заполняем колонку
                            foreach (System.Data.DataRow row in table.Rows)
                            {
                                string filePath = row["FilePath"]?.ToString();
                                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                                    row["OpenFile"] = "Открыть файл";
                                else
                                    row["OpenFile"] = "Файл недоступен";
                            }

                            dgvSubmissions.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки работ:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTasks.SelectedItem != null)
            {
                var task = cmbTasks.SelectedItem;
                int taskId = (int)task.GetType().GetProperty("Id").GetValue(task);
                LoadSubmissions(taskId);
            }
        }

        private void dgvSubmissions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvSubmissions.Columns["OpenFile"].Index && e.RowIndex >= 0)
            {
                string filePath = dgvSubmissions.Rows[e.RowIndex].Cells["FilePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(filePath) && System.IO.File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show("Файл не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnSetGrade_Click(object sender, EventArgs e)
        {
            if (dgvSubmissions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите работу для оценки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int submissionId = Convert.ToInt32(dgvSubmissions.SelectedRows[0].Cells["SubmissionId"].Value);
            int? grade = cmbGrade.SelectedIndex == 0 ? (int?)null : cmbGrade.SelectedIndex;
            string comment = txtComment.Text.Trim();

            try
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Submissions 
                        SET Grade = @grade, Comment = @comment 
                        WHERE Id = @submissionId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@grade", grade.HasValue ? (object)grade.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@comment", comment);
                        cmd.Parameters.AddWithValue("@submissionId", submissionId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Оценка успешно сохранена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Обновляем таблицу
                if (cmbTasks.SelectedItem != null)
                {
                    var task = cmbTasks.SelectedItem;
                    int taskId = (int)task.GetType().GetProperty("Id").GetValue(task);
                    LoadSubmissions(taskId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении оценки:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSubmissions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSubmissions.SelectedRows.Count > 0)
            {
                var row = dgvSubmissions.SelectedRows[0];
                int grade = Convert.ToInt32(row.Cells["Grade"].Value);
                string comment = row.Cells["Comment"].Value?.ToString() ?? "";

                cmbGrade.SelectedIndex = grade == 0 ? 0 : grade;
                txtComment.Text = comment;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(900, 600);
            this.Text = "Проверить задания";

            int centerX = (this.Width - 300) / 2;

            lblTitle = new Label
            {
                Text = "Проверить задания",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(350, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            lblSelectTask = new Label
            {
                Text = "Выберите задание:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(50, 70),
                Size = new Size(150, 20)
            };
            FormStyler.StyleLabel(lblSelectTask);
            this.Controls.Add(lblSelectTask);

            cmbTasks = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(300, 30),
                Location = new Point(200, 70),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Title"
            };
            cmbTasks.SelectedIndexChanged += cmbTasks_SelectedIndexChanged;
            this.Controls.Add(cmbTasks);

            dgvSubmissions = new DataGridView
            {
                Location = new Point(50, 120),
                Size = new Size(800, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            // Добавим колонку "Открыть файл"

            dgvSubmissions.CellContentClick += dgvSubmissions_CellContentClick;
            dgvSubmissions.SelectionChanged += dgvSubmissions_SelectionChanged;
            this.Controls.Add(dgvSubmissions);

            lblGrade = new Label
            {
                Text = "Оценка:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(50, 440),
                Size = new Size(100, 20)
            };
            FormStyler.StyleLabel(lblGrade);
            this.Controls.Add(lblGrade);

            cmbGrade = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(100, 30),
                Location = new Point(150, 440),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGrade.Items.Add("Не выставлена");
            for (int i = 1; i <= 5; i++)
                cmbGrade.Items.Add(i.ToString());
            cmbGrade.SelectedIndex = 0;
            this.Controls.Add(cmbGrade);

            lblComment = new Label
            {
                Text = "Комментарий:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(270, 440),
                Size = new Size(100, 20)
            };
            FormStyler.StyleLabel(lblComment);
            this.Controls.Add(lblComment);

            txtComment = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(400, 30),
                Location = new Point(370, 440),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtComment);
            this.Controls.Add(txtComment);

            btnSetGrade = new Button
            {
                Text = "Сохранить оценку",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(50, 490)
            };
            FormStyler.StyleButton(btnSetGrade, Color.FromArgb(0, 123, 255));
            btnSetGrade.Click += btnSetGrade_Click;
            this.Controls.Add(btnSetGrade);

            btnCancel = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(220, 490)
            };
            FormStyler.StyleButton(btnCancel, Color.FromArgb(220, 53, 69));
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);
        }
    }
}