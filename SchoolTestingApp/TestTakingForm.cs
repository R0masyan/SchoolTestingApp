using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class TestTakingForm : StyledForm
    {
        private int testId;
        private string testName;
        private List<QuestionData> questions = new List<QuestionData>();
        private int currentQuestionIndex = 0;
        private Dictionary<int, object> userAnswers = new Dictionary<int, object>();
        private Label lblTestTitle;
        private Label lblQuestionNumber;
        private Label lblQuestionText;
        private Panel pnlAnswerArea;
        private Button btnNext;
        private Button btnPrevious;
        private Button btnFinish;
        public TestTakingForm(int testId, string testName)
        {
            this.testId = testId;
            this.testName = testName;
            ApplyModernStyle();
            LoadQuestions();
        }
        private class QuestionData
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public string Type { get; set; }
            public List<OptionData> Options { get; set; } = new List<OptionData>();
            public string CorrectTextAnswer { get; set; }
        }
        private class OptionData
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public bool IsCorrect { get; set; }
        }
        private void LoadQuestions()
        {
            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
SELECT Id, Text, QuestionType
FROM Questions
WHERE TestId = @testId
ORDER BY Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@testId", testId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var question = new QuestionData
                                {
                                    Id = (int)reader["Id"],
                                    Text = reader["Text"].ToString(),
                                    Type = reader["QuestionType"].ToString()
                                };

                                questions.Add(question);
                            }
                        }
                    }

                    foreach (var question in questions)
                    {
                        string optionsQuery = @"
SELECT Id, Text, IsCorrect
FROM Options
WHERE QuestionId = @questionId";

                        using (SqlCommand cmd = new SqlCommand(optionsQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@questionId", question.Id);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var option = new OptionData
                                    {
                                        Id = (int)reader["Id"],
                                        Text = reader["Text"].ToString(),
                                        IsCorrect = (bool)reader["IsCorrect"]
                                    };

                                    question.Options.Add(option);

                                    if (question.Type == "TextAnswer" && option.IsCorrect)
                                    {
                                        question.CorrectTextAnswer = option.Text;
                                    }
                                }
                            }
                        }
                    }

                    if (questions.Count > 0)
                    {
                        ShowQuestion(currentQuestionIndex);
                    }
                    else
                    {
                        MessageBox.Show("В тесте нет вопросов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке вопросов:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void ShowQuestion(int index)
        {
            if (index < 0 || index >= questions.Count)
            {
                return;
            }

            var question = questions[index];

            lblQuestionNumber.Text = $"Вопрос {index + 1} из {questions.Count}";
            lblQuestionText.Text = question.Text;

            pnlAnswerArea.Controls.Clear();

            if (question.Type == "MultipleChoice")
            {
                int top = 10;
                for (int i = 0; i < question.Options.Count; i++)
                {
                    var option = question.Options[i];
                    var radioButton = new RadioButton
                    {
                        Text = option.Text,
                        Location = new Point(10, top),
                        Size = new Size(400, 20),
                        Name = $"rbOption{i}",
                        Tag = option.Id
                    };

                    if (userAnswers.ContainsKey(index) && userAnswers[index] is int selectedId && selectedId == option.Id)
                    {
                        radioButton.Checked = true;
                    }

                    pnlAnswerArea.Controls.Add(radioButton);
                    top += 30;
                }
            }
            else if (question.Type == "TextAnswer")
            {
                var textBox = new TextBox
                {
                    Location = new Point(10, 10),
                    Size = new Size(300, 20),
                    Name = "txtTextAnswer"
                };

                if (userAnswers.ContainsKey(index) && userAnswers[index] is string answer)
                {
                    textBox.Text = answer;
                }

                pnlAnswerArea.Controls.Add(textBox);
            }

            btnPrevious.Visible = index > 0;
            btnNext.Visible = index < questions.Count - 1;
            btnFinish.Visible = index == questions.Count - 1;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            currentQuestionIndex++;
            ShowQuestion(currentQuestionIndex);
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            currentQuestionIndex--;
            ShowQuestion(currentQuestionIndex);
        }
        private void btnFinish_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();
            CalculateAndSaveResults();
            FadeOut();
        }
        private void SaveCurrentAnswer()
        {
            var question = questions[currentQuestionIndex];

            if (question.Type == "MultipleChoice")
            {
                foreach (RadioButton rb in pnlAnswerArea.Controls)
                {
                    if (rb.Checked)
                    {
                        userAnswers[currentQuestionIndex] = (int)rb.Tag;
                        return;
                    }
                }
                userAnswers[currentQuestionIndex] = null;
            }
            else if (question.Type == "TextAnswer")
            {
                var textBox = pnlAnswerArea.Controls[0] as TextBox;
                userAnswers[currentQuestionIndex] = textBox?.Text?.Trim();
            }
        }
        private void CalculateAndSaveResults()
        {
            int correctCount = 0;

            for (int i = 0; i < questions.Count; i++)
            {
                var question = questions[i];
                var userAnswer = userAnswers.ContainsKey(i) ? userAnswers[i] : null;

                if (question.Type == "MultipleChoice")
                {
                    if (userAnswer is int selectedOptionId)
                    {
                        var correctOption = question.Options.Find(o => o.IsCorrect);
                        if (correctOption != null && correctOption.Id == selectedOptionId)
                        {
                            correctCount++;
                        }
                    }
                }
                else if (question.Type == "TextAnswer")
                {
                    if (userAnswer is string userText && !string.IsNullOrEmpty(userText))
                    {
                        if (string.Equals(userText, question.CorrectTextAnswer, StringComparison.OrdinalIgnoreCase))
                        {
                            correctCount++;
                        }
                    }
                }
            }

            string connectionString = System.Configuration.ConfigurationManager
                .AppSettings["ConnectionString"];

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string insertQuery = @"
INSERT INTO Results (StudentId, TestId, Score, TotalQuestions, CompletedAt)
VALUES (@studentId, @testId, @score, @total, @completedAt)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", StudentSession.StudentId);
                        cmd.Parameters.AddWithValue("@testId", testId);
                        cmd.Parameters.AddWithValue("@score", correctCount);
                        cmd.Parameters.AddWithValue("@total", questions.Count);
                        cmd.Parameters.AddWithValue("@completedAt", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show($"Тест завершён!\nВы набрали {correctCount} из {questions.Count} баллов.",
                    "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении результата:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyModernStyle()
        {
            this.Size = new Size(700, 550);

            lblTestTitle = new Label
            {
                Text = testName,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(600, 30)
            };
            FormStyler.StyleLabel(lblTestTitle);
            this.Controls.Add(lblTestTitle);

            lblQuestionNumber = new Label
            {
                Text = "Вопрос 1 из 1",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 70),
                Size = new Size(200, 25)
            };
            FormStyler.StyleLabel(lblQuestionNumber);
            this.Controls.Add(lblQuestionNumber);

            lblQuestionText = new Label
            {
                Text = "Текст вопроса",
                Font = new Font("Segoe UI", 10),
                Location = new Point(20, 110),
                Size = new Size(600, 60),
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft
            };
            FormStyler.StyleLabel(lblQuestionText);
            this.Controls.Add(lblQuestionText);

            pnlAnswerArea = new Panel
            {
                Location = new Point(20, 180),
                Size = new Size(660, 200),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlAnswerArea);

            btnPrevious = new Button
            {
                Text = "Назад",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(20, 430),
                Visible = false
            };
            FormStyler.StyleButton(btnPrevious, Color.FromArgb(40, 167, 69));
            btnPrevious.Click += btnPrevious_Click;
            this.Controls.Add(btnPrevious);

            btnNext = new Button
            {
                Text = "Далее",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(100, 35),
                Location = new Point(140, 430)
            };
            FormStyler.StyleButton(btnNext, Color.FromArgb(0, 123, 255));
            btnNext.Click += btnNext_Click;
            this.Controls.Add(btnNext);

            btnFinish = new Button
            {
                Text = "Завершить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 35),
                Location = new Point(260, 430),
                Visible = false
            };
            FormStyler.StyleButton(btnFinish, Color.FromArgb(220, 53, 69));
            btnFinish.Click += btnFinish_Click;
            this.Controls.Add(btnFinish);
        }
    }
}