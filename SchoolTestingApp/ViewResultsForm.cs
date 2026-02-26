using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace SchoolTestingApp
{
    public partial class ViewResultsForm : StyledForm
    {
        private Label lblTitle;
        private ComboBox cmbTests;
        private DataGridView dgvResults;
        private Button btnRefresh;
        private Button btnCloseForm;
        private Button btnExportToExcel;

        public ViewResultsForm()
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
                SELECT Id, Title
                FROM Tests
                WHERE CreatedBy = @createdBy
                ORDER BY CreatedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@createdBy", StudentSession.StudentId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cmbTests.Items.Clear();
                            while (reader.Read())
                            {
                                var test = new
                                {
                                    Id = (int)reader["Id"],
                                    Title = reader["Title"].ToString()
                                };
                                cmbTests.Items.Add(test);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тестов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadResults(int testId)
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
                    s.FirstName + ' ' + s.LastName AS 'Ученик',
                    r.Score AS 'Набрано баллов',
                    r.TotalQuestions AS 'Всего вопросов',
                    r.CompletedAt AS 'Дата прохождения'
                FROM Results r
                INNER JOIN Students s ON r.StudentId = s.Id
                WHERE r.TestId = @testId
                ORDER BY r.CompletedAt DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@testId", testId);

                        using (var adapter = new System.Data.SqlClient.SqlDataAdapter(cmd))
                        {
                            var dataTable = new System.Data.DataTable();
                            adapter.Fill(dataTable);

                            dgvResults.DataSource = dataTable;

                            StyleDataGridView();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке результатов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTests_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTests.SelectedItem != null)
            {
                var selectedTest = cmbTests.SelectedItem;
                int testId = (int)selectedTest.GetType().GetProperty("Id").GetValue(selectedTest);
                LoadResults(testId);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTests();
            if (cmbTests.Items.Count > 0)
            {
                cmbTests.SelectedIndex = 0;
            }
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            if (dgvResults.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = "Результаты.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                ExportToExcel(saveDialog.FileName);
            }
        }
        private void ExportToExcel(string filePath)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Результаты");

                    int currentRow = 1;
                    var titleCell = worksheet.Cell(currentRow, 1);
                    titleCell.Value = $"Отчет об успеваемости по тестированию";
                    titleCell.Style.Font.SetBold();
                    titleCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                    worksheet.Range(titleCell.Address, worksheet.Cell(currentRow, 5).Address).Merge();
                    currentRow += 2;

                    int currentYear = DateTime.Now.Year;
                    string nextYear = (currentYear + 1).ToString();
                    string academicYear = $"{currentYear}/{nextYear}";

                    worksheet.Cell(currentRow, 1).Value = "Учебный год:";
                    worksheet.Cell(currentRow, 2).Value = academicYear;
                    currentRow++;

                    DateTime testDate = DateTime.Now;
                    worksheet.Cell(currentRow, 1).Value = "Период:";
                    worksheet.Cell(currentRow, 2).Value = $"с {testDate:dd.MM.yyyy} по {testDate.AddDays(30):dd.MM.yyyy}";
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Учитель:";
                    worksheet.Cell(currentRow, 2).Value = StudentSession.FullName;
                    currentRow++;

                    string selectedTestTitle = "Не выбрано";
                    if (cmbTests.SelectedItem != null)
                    {
                        var test = cmbTests.SelectedItem;
                        selectedTestTitle = test.GetType().GetProperty("Title").GetValue(test).ToString();
                    }
                    worksheet.Cell(currentRow, 1).Value = "Тест:";
                    worksheet.Cell(currentRow, 2).Value = selectedTestTitle;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Предмет:";
                    worksheet.Cell(currentRow, 2).Value = "Предмет";
                    currentRow += 2;

                    for (int i = 0; i < dgvResults.Columns.Count; i++)
                    {
                        worksheet.Cell(currentRow, i + 1).Value = dgvResults.Columns[i].HeaderText;
                        worksheet.Cell(currentRow, i + 1).Style.Font.SetBold();
                        worksheet.Cell(currentRow, i + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    }
                    currentRow++;

                    for (int i = 0; i < dgvResults.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvResults.Columns.Count; j++)
                        {
                            if (dgvResults.Rows[i].Cells[j].Value != null)
                            {
                                worksheet.Cell(currentRow, j + 1).Value = dgvResults.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                        currentRow++;
                    }

                    var dataRange = worksheet.Range(worksheet.Cell(1, 1), worksheet.Cell(currentRow - 1, dgvResults.Columns.Count));
                    dataRange.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Columns().AdjustToContents();

                    currentRow += 2;

                    worksheet.Cell(currentRow, 1).Value = "Утверждаю результаты:";
                    worksheet.Cell(currentRow, 2).Value = StudentSession.FullName;
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Подпись:";
                    var signatureCell = worksheet.Cell(currentRow, 2);
                    signatureCell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    signatureCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    currentRow++;

                    worksheet.Cell(currentRow, 1).Value = "Дата:";
                    var dateCell = worksheet.Cell(currentRow, 2);
                    dateCell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    dateCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                    workbook.SaveAs(filePath);

                    MessageBox.Show("Данные успешно экспортированы в Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetAcademicYear()
        {
            int currentYear = DateTime.Now.Year;
            string nextYear = (currentYear + 1).ToString();
            return $"{currentYear}/{nextYear}";
        }

        private string GetPeriod()
        {
            DateTime startDate = DateTime.Now;
            DateTime endDate = startDate.AddMonths(1);
            return $"с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(800, 600);
            int formWidth = this.Width;
            int elementWidth = 250;
            int elementHeight = 30;
            int labelHeight = 20;
            int centerX = (formWidth - elementWidth) / 2;

            lblTitle = new Label
            {
                Text = "Результаты учеников по тесту",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(240, 20),
                Size = new Size(300, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            cmbTests = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 70),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Title"
            };
            cmbTests.SelectedIndexChanged += cmbTests_SelectedIndexChanged;
            this.Controls.Add(cmbTests);

            dgvResults = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(760, 350),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvResults);

            btnRefresh = new Button
            {
                Text = "Обновить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(20, 490)
            };
            FormStyler.StyleButton(btnRefresh, Color.FromArgb(40, 167, 69));
            btnRefresh.Click += btnRefresh_Click;
            this.Controls.Add(btnRefresh);

            btnExportToExcel = new Button
            {
                Text = "Экспорт в Excel",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(160, 490)
            };
            FormStyler.StyleButton(btnExportToExcel, Color.FromArgb(255, 193, 7));
            btnExportToExcel.Click += btnExportToExcel_Click;
            this.Controls.Add(btnExportToExcel);

            btnCloseForm = new Button
            {
                Text = "Закрыть",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(330, 490)
            };
            FormStyler.StyleButton(btnCloseForm, Color.FromArgb(0, 123, 255));
            btnCloseForm.Click += btnCloseForm_Click;
            this.Controls.Add(btnCloseForm);
        }

        private void StyleDataGridView()
        {
            FormStyler.StyleDataGridView(dgvResults);
        }
    }
}