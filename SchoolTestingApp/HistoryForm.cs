using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class HistoryForm : StyledForm
    {
        private Button btnRefresh;
        private Button btnCloseForm;
        private Label lblTitle;
        private DataGridView dgvHistory;
        public HistoryForm()
        {
            ApplyModernStyle();
            LoadHistory();
        }

        private void LoadHistory()
        {
            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT 
                    t.Title AS 'Тест',
                    r.Score AS 'Набрано баллов',
                    r.TotalQuestions AS 'Всего вопросов',
                    r.CompletedAt AS 'Дата прохождения'
                FROM Results r
                INNER JOIN Tests t ON r.TestId = t.Id
                WHERE r.StudentId = @studentId
                ORDER BY r.CompletedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", StudentSession.StudentId);

                        using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                        {
                            var dataTable = new System.Data.DataTable();
                            adapter.Fill(dataTable);

                            dgvHistory.DataSource = dataTable;
                            StyleDataGridView();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке истории:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            FadeOut();
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(700, 500);

            lblTitle = new Label
            {
                Text = "История прохождения",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(240, 20),
                Size = new Size(250, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            dgvHistory = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(660, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvHistory);

            btnRefresh = new Button
            {
                Text = "Обновить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(20, 390)
            };
            FormStyler.StyleButton(btnRefresh, Color.FromArgb(0, 123, 255));
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnCloseForm = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(160, 390)
            };
            FormStyler.StyleButton(btnCloseForm, Color.FromArgb(220, 53, 69));
            btnCloseForm.Click += btnCloseForm_Click;
            this.Controls.Add(btnCloseForm);

            this.Resize += (s, e) =>
            {
                dgvHistory.Location = new Point(20, 70);
                dgvHistory.Size = new Size(this.Width - 40, 300);

                btnRefresh.Location = new Point(20, 390);
                btnCloseForm.Location = new Point(160, 390);
            };
        }
        private void StyleDataGridView()
        {
            FormStyler.StyleDataGridView(dgvHistory);
        }
    }
}