using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class AddQuestionForm : StyledForm
    {
        public CreateTestForm.QuestionData Question { get; private set; }
        private List<TextBox> optionTextBoxes = new List<TextBox>();
        private List<CheckBox> correctCheckBoxes = new List<CheckBox>();
        private Label lblTitle;
        private Label lblQuestionType;
        private ComboBox cmbQuestionType;
        private Label lblQuestionText;
        private TextBox txtQuestionText;
        private Panel pnlOptions;
        private Button btnAddOption;
        private Label lblCorrectTextAnswer;
        private TextBox txtCorrectTextAnswer;
        private Button btnSaveQuestion;
        private Button btnCancel;
        public AddQuestionForm()
        {
            ApplyModernStyle();
        }

        private void CmbQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isMultipleChoice = cmbQuestionType.SelectedIndex == 0;

            pnlOptions.Visible = isMultipleChoice;
            btnAddOption.Visible = isMultipleChoice;
            lblCorrectTextAnswer.Visible = !isMultipleChoice;
            txtCorrectTextAnswer.Visible = !isMultipleChoice;
        }

        private void btnAddOption_Click(object sender, EventArgs e)
        {
            int index = optionTextBoxes.Count;
            var optionLabel = new Label
            {
                Text = $"Вариант {index + 1}:",
                Location = new Point(10, 10 + index * 30),
                Size = new Size(60, 20)
            };
            var optionTextBox = new TextBox
            {
                Location = new Point(80, 10 + index * 30),
                Size = new Size(200, 20),
                Name = $"txtOption{index}"
            };
            var correctCheckBox = new CheckBox
            {
                Location = new Point(300, 10 + index * 30),
                Size = new Size(100, 20),
                Name = $"chkCorrect{index}"
            };
            pnlOptions.Controls.Add(optionLabel);
            pnlOptions.Controls.Add(optionTextBox);
            pnlOptions.Controls.Add(correctCheckBox);
            optionTextBoxes.Add(optionTextBox);
            correctCheckBoxes.Add(correctCheckBox);
        }

        private void btnSaveQuestion_Click(object sender, EventArgs e)
        {
            string questionText = txtQuestionText.Text.Trim();
            if (string.IsNullOrEmpty(questionText))
            {
                MessageBox.Show("Введите текст вопроса!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isMultipleChoice = cmbQuestionType.SelectedIndex == 0;
            if (isMultipleChoice)
            {
                if (optionTextBoxes.Count == 0)
                {
                    MessageBox.Show("Добавьте хотя бы один вариант!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool hasCorrect = false;
                foreach (var chk in correctCheckBoxes)
                {
                    if (chk.Checked) hasCorrect = true;
                }
                if (!hasCorrect)
                {
                    MessageBox.Show("Выберите хотя бы один правильный вариант!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(txtCorrectTextAnswer.Text.Trim()))
                {
                    MessageBox.Show("Введите правильный ответ!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            Question = new CreateTestForm.QuestionData
            {
                Text = questionText,
                Type = isMultipleChoice ? "MultipleChoice" : "TextAnswer"
            };

            if (isMultipleChoice)
            {
                for (int i = 0; i < optionTextBoxes.Count; i++)
                {
                    Question.Options.Add(new CreateTestForm.OptionData
                    {
                        Text = optionTextBoxes[i].Text,
                        IsCorrect = correctCheckBoxes[i].Checked
                    });
                }
            }
            else
            {
                Question.CorrectTextAnswer = txtCorrectTextAnswer.Text.Trim();
            }

            this.DialogResult = DialogResult.OK;
            FadeOut();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            FadeOut();
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(600, 600);

            int formWidth = this.Width;
            int elementWidth = 450;
            int elementHeight = 30;
            int labelHeight = 20;
            int textBoxHeight = 100;

            int centerX = (formWidth - elementWidth) / 2;

            lblTitle = new Label
            {
                Text = "Добавить вопрос",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(220, 20),
                Size = new Size(200, 30)
            };
            FormStyler.StyleLabel(lblTitle);
            this.Controls.Add(lblTitle);

            lblQuestionType = new Label
            {
                Text = "Тип вопроса:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 70),
                Size = new Size(100, labelHeight)
            };
            FormStyler.StyleLabel(lblQuestionType);
            this.Controls.Add(lblQuestionType);

            cmbQuestionType = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 90),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(255, 255, 255)
            };
            cmbQuestionType.Items.Add("Один из вариантов");
            cmbQuestionType.Items.Add("Текстовый ответ");
            cmbQuestionType.SelectedIndex = 0; // по умолчанию первый
            cmbQuestionType.SelectedIndexChanged += CmbQuestionType_SelectedIndexChanged;
            this.Controls.Add(cmbQuestionType);

            lblQuestionText = new Label
            {
                Text = "Текст вопроса:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 130),
                Size = new Size(120, labelHeight)
            };
            FormStyler.StyleLabel(lblQuestionText);
            this.Controls.Add(lblQuestionText);

            txtQuestionText = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, textBoxHeight),
                Location = new Point(centerX, 150),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            FormStyler.StyleTextBox(txtQuestionText);
            this.Controls.Add(txtQuestionText);

            pnlOptions = new Panel
            {
                Location = new Point(centerX, 270),
                Size = new Size(elementWidth, 150),
                BackColor = Color.FromArgb(245, 245, 245),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };
            this.Controls.Add(pnlOptions);

            btnAddOption = new Button
            {
                Text = "Добавить вариант",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 30),
                Location = new Point(centerX, 430)
            };
            FormStyler.StyleButton(btnAddOption, Color.FromArgb(40, 167, 69));
            btnAddOption.Click += btnAddOption_Click;
            this.Controls.Add(btnAddOption);

            lblCorrectTextAnswer = new Label
            {
                Text = "Правильный ответ:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(centerX, 430),
                Size = new Size(120, labelHeight)
            };
            FormStyler.StyleLabel(lblCorrectTextAnswer);
            this.Controls.Add(lblCorrectTextAnswer);

            txtCorrectTextAnswer = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 450),
                BorderStyle = BorderStyle.FixedSingle
            };
            FormStyler.StyleTextBox(txtCorrectTextAnswer);
            this.Controls.Add(txtCorrectTextAnswer);

            btnSaveQuestion = new Button
            {
                Text = "Сохранить вопрос",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(centerX, 500)
            };
            FormStyler.StyleButton(btnSaveQuestion, Color.FromArgb(0, 123, 255));
            btnSaveQuestion.Click += btnSaveQuestion_Click;
            this.Controls.Add(btnSaveQuestion);

            btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(150, 35),
                Location = new Point(centerX + 170, 500)
            };
            FormStyler.StyleButton(btnCancel, Color.FromArgb(220, 53, 69));
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);

            lblCorrectTextAnswer.Visible = false;
            txtCorrectTextAnswer.Visible = false;
            this.Resize += (s, e) =>
            {
                int newCenterX = (this.Width - 450) / 2;

                cmbQuestionType.Location = new Point(newCenterX, 90);
                txtQuestionText.Location = new Point(newCenterX, 150);
                pnlOptions.Location = new Point(newCenterX, 270);
                pnlOptions.Size = new Size(this.Width - 2 * newCenterX, 150);
                btnAddOption.Location = new Point(newCenterX, 430);
                lblCorrectTextAnswer.Location = new Point(newCenterX, 430);
                txtCorrectTextAnswer.Location = new Point(newCenterX, 450);
                btnSaveQuestion.Location = new Point(newCenterX, 500);
                btnCancel.Location = new Point(newCenterX + 170, 500);
            };
        }
    }
}