using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class ViewOwnTestsForm : StyledForm
    {
        private Label lblTitle;
        private DataGridView dgvTests;
        private Button btnDeleteTest;
        private Button btnRefresh;
        private Button btnCloseForm;

        public ViewOwnTestsForm()
        {
            ApplyModernStyle();
            LoadTests();
        }
        private void LoadTests()
        {
            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                SELECT Id, Title, Description, CreatedAt
                FROM Tests
                WHERE CreatedBy = @createdBy
                ORDER BY CreatedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@createdBy", StudentSession.StudentId);

                        using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                        {
                            var dataTable = new System.Data.DataTable();
                            adapter.Fill(dataTable);

                            dgvTests.DataSource = dataTable;

                            if (dgvTests.Columns["Id"] != null)
                                dgvTests.Columns["Id"].Visible = false;

                            if (dgvTests.Columns["Title"] != null)
                                dgvTests.Columns["Title"].HeaderText = "Название";

                            if (dgvTests.Columns["Description"] != null)
                                dgvTests.Columns["Description"].HeaderText = "Описание";

                            if (dgvTests.Columns["CreatedAt"] != null)
                                dgvTests.Columns["CreatedAt"].HeaderText = "Дата создания";

                            StyleDataGridView();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тестов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDeleteTest_Click(object sender, EventArgs e)
        {
            if (dgvTests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите тест для удаления!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvTests.SelectedRows[0];
            int testId = (int)selectedRow.Cells["Id"].Value;
            string testName = selectedRow.Cells["Title"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить тест '{testName}'?\nВсе вопросы и результаты будут удалены!",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string connectionString = System.Configuration.ConfigurationManager
                    .AppSettings["ConnectionString"];

                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();

                        string deleteQuery = "DELETE FROM Tests WHERE Id = @testId AND CreatedBy = @createdBy";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@testId", testId);
                            cmd.Parameters.AddWithValue("@createdBy", StudentSession.StudentId);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Тест успешно удалён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadTests();
                            }
                            else
                            {
                                MessageBox.Show("Ошибка при удалении. Возможно, тест не принадлежит вам.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении теста:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTests();
        }
        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            FadeOut();
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(800, 550);

            lblTitle = new Label
            {
                Text = "Мои тесты",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(340, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            dgvTests = new DataGridView
            {
                Location = new Point(20, 70),
                Size = new Size(760, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvTests);

            btnDeleteTest = new Button
            {
                Text = "Удалить тест",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(20, 390)
            };
            FormStyler.StyleButton(btnDeleteTest, Color.FromArgb(220, 53, 69));
            btnDeleteTest.Click += btnDeleteTest_Click;
            this.Controls.Add(btnDeleteTest);

            btnRefresh = new Button
            {
                Text = "Обновить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(160, 390)
            };
            FormStyler.StyleButton(btnRefresh, Color.FromArgb(40, 167, 69));
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnCloseForm = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(300, 390)
            };
            FormStyler.StyleButton(btnCloseForm, Color.FromArgb(0, 123, 255));
            btnCloseForm.Click += btnCloseForm_Click;
            this.Controls.Add(btnCloseForm);
        }
        private void StyleDataGridView()
        {
            FormStyler.StyleDataGridView(dgvTests);
        }
    }
}