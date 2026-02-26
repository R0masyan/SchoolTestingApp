using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class CreateTestForm : StyledForm
    {
        private List<QuestionData> questions = new List<QuestionData>();
        private Label lblTitle;
        private Label lblTestTitle;
        private TextBox txtTestTitle;
        private Label lblTestDescription;
        private TextBox txtTestDescription;
        private ListBox lstQuestions;
        private Button btnAddQuestion;
        private Button btnSaveTest;
        private Button btnCancel;
        public CreateTestForm()
        {
            ApplyModernStyle();
        }
        public class QuestionData
        {
            public string Text { get; set; }
            public string Type { get; set; }
            public List<OptionData> Options { get; set; } = new List<OptionData>();
            public string CorrectTextAnswer { get; set; }
        }
        public class OptionData
        {
            public string Text { get; set; }
            public bool IsCorrect { get; set; }
        }
        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            this.Hide();
            var addQuestionForm = new AddQuestionForm();
            if (addQuestionForm.ShowDialog() == DialogResult.OK)
            {
                this.Show();
                questions.Add(addQuestionForm.Question);
                lstQuestions.Items.Add($"{addQuestionForm.Question.Text} ({addQuestionForm.Question.Type})");
            }
            else
            {
                this.Show();
            }
        }
        private void btnSaveTest_Click(object sender, EventArgs e)
        {
            string title = txtTestTitle.Text.Trim();
            string description = txtTestDescription.Text;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Введите название теста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (questions.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один вопрос!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string testQuery = @"
                                INSERT INTO Tests (Title, Description, CreatedBy, CreatedAt)
                                VALUES (@title, @desc, @createdBy, @createdAt);
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand cmd = new SqlCommand(testQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@title", title);
                                cmd.Parameters.AddWithValue("@desc", description);
                                cmd.Parameters.AddWithValue("@createdBy", StudentSession.StudentId);
                                cmd.Parameters.AddWithValue("@createdAt", DateTime.Now);

                                int testId = Convert.ToInt32(cmd.ExecuteScalar());

                                foreach (var question in questions)
                                {
                                    string questionQuery = @"
                                        INSERT INTO Questions (TestId, Text, QuestionType)
                                        VALUES (@testId, @text, @type);
                                        SELECT SCOPE_IDENTITY();";

                                    using (SqlCommand qCmd = new SqlCommand(questionQuery, conn, transaction))
                                    {
                                        qCmd.Parameters.AddWithValue("@testId", testId);
                                        qCmd.Parameters.AddWithValue("@text", question.Text);
                                        qCmd.Parameters.AddWithValue("@type", question.Type);

                                        int questionId = Convert.ToInt32(qCmd.ExecuteScalar());

                                        if (question.Type == "MultipleChoice")
                                        {
                                            foreach (var option in question.Options)
                                            {
                                                string optionQuery = @"
                                                    INSERT INTO Options (QuestionId, Text, IsCorrect)
                                                    VALUES (@qId, @text, @correct)";

                                                using (SqlCommand oCmd = new SqlCommand(optionQuery, conn, transaction))
                                                {
                                                    oCmd.Parameters.AddWithValue("@qId", questionId);
                                                    oCmd.Parameters.AddWithValue("@text", option.Text);
                                                    oCmd.Parameters.AddWithValue("@correct", option.IsCorrect);
                                                    oCmd.ExecuteNonQuery();
                                                }
                                            }
                                        }
                                        else if (question.Type == "TextAnswer")
                                        {
                                            string optionQuery = @"
                                                INSERT INTO Options (QuestionId, Text, IsCorrect)
                                                VALUES (@qId, @text, 1)";
                                            using (SqlCommand oCmd = new SqlCommand(optionQuery, conn, transaction))
                                            {
                                                oCmd.Parameters.AddWithValue("@qId", questionId);
                                                oCmd.Parameters.AddWithValue("@text", question.CorrectTextAnswer);
                                                oCmd.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                                transaction.Commit();
                                MessageBox.Show("Тест успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close();
                            }
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении теста:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            FadeOut();
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(700, 600);

            int formWidth = this.Width;
            int elementWidth = 500;
            int elementHeight = 30;
            int labelHeight = 20;
            int textBoxHeight = 100;
            int centerX = (formWidth - elementWidth) / 2;

            lblTitle = new Label
            {
                Text = "Создание теста",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(280, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            lblTestTitle = new Label
            {
                Text = "Название:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 70),
                Size = new Size(100, labelHeight)
            };
            FormStyler.StyleLabel(lblTestTitle);
            this.Controls.Add(lblTestTitle);

            txtTestTitle = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 90),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtTestTitle);
            this.Controls.Add(txtTestTitle);

            lblTestDescription = new Label
            {
                Text = "Описание:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 130),
                Size = new Size(100, labelHeight)
            };
            FormStyler.StyleLabel(lblTestDescription);
            this.Controls.Add(lblTestDescription);

            txtTestDescription = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, textBoxHeight),
                Location = new Point(centerX, 150),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            FormStyler.StyleTextBox(txtTestDescription);
            this.Controls.Add(txtTestDescription);

            lstQuestions = new ListBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, 150),
                Location = new Point(centerX, 270),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = SelectionMode.One
            };
            this.Controls.Add(lstQuestions);

            btnAddQuestion = new Button
            {
                Text = "Добавить вопрос",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(centerX, 430)
            };
            FormStyler.StyleButton(btnAddQuestion, Color.FromArgb(40, 167, 69));
            btnAddQuestion.Click += btnAddQuestion_Click;
            this.Controls.Add(btnAddQuestion);

            btnSaveTest = new Button
            {
                Text = "Сохранить тест",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(centerX + 170, 430)
            };
            FormStyler.StyleButton(btnSaveTest, Color.FromArgb(0, 123, 255));
            btnSaveTest.Click += btnSaveTest_Click;
            this.Controls.Add(btnSaveTest);

            btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(centerX + 340, 430)
            };
            FormStyler.StyleButton(btnCancel, Color.FromArgb(220, 53, 69));
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);

            this.Resize += (s, e) =>
            {
                int newCenterX = (this.Width - 500) / 2;

                txtTestTitle.Location = new Point(newCenterX, 90);
                txtTestDescription.Location = new Point(newCenterX, 150);
                lstQuestions.Location = new Point(newCenterX, 270);
                lstQuestions.Size = new Size(this.Width - 2 * newCenterX, 150);

                btnAddQuestion.Location = new Point(newCenterX, 430);
                btnSaveTest.Location = new Point(newCenterX + 170, 430);
                btnCancel.Location = new Point(newCenterX + 340, 430);
            };
        }
    }
}