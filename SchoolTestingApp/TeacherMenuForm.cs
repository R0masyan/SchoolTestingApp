using System;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class TeacherMenuForm : StyledForm
    {
        private Label lblWelcome;
        private Button btnCreateTest;
        private Button btnViewResults;
        private Button btnViewOwnTests;
        private Button btnLogout;
        public TeacherMenuForm()
        {
            ApplyModernStyle();
        }
        private void btnCreateTest_Click(object sender, EventArgs e)
        {
            var createTestForm = new CreateTestForm();
            createTestForm.ShowDialog();
        }


        private void btnViewResults_Click(object sender, EventArgs e)
        {
            var viewResultsForm = new ViewResultsForm();
            viewResultsForm.ShowDialog();
        }

        private Button btnCreateTask;

        private Button btnReviewTasks;

        private void btnViewOwnTests_Click(object sender, EventArgs e)
        {
            var viewTestsForm = new ViewOwnTestsForm();
            viewTestsForm.ShowDialog();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            FadeOut();
        }

        // Оптимизировано: 20.01.2025

        private void ApplyModernStyle()
        {
            this.Size = new Size(500, 550);

            int formWidth = this.Width;
            int elementWidth = 250;
            int elementHeight = 40;
            int labelHeight = 40;

            int centerX = (formWidth - elementWidth) / 2;

            lblWelcome = new Label
            {
                Text = $"Учитель: {StudentSession.FullName}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(centerX - 40, 50),
                Size = new Size(300, labelHeight)
            };
            FormStyler.StyleLabel(lblWelcome);
            this.Controls.Add(lblWelcome);

            btnCreateTest = new Button
            {
                Text = "Создать тест",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 120)
            };
            FormStyler.StyleButton(btnCreateTest, Color.FromArgb(0, 123, 255));
            btnCreateTest.Click += btnCreateTest_Click;
            this.Controls.Add(btnCreateTest);

            btnViewResults = new Button
            {
                Text = "Просмотр результатов",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 180)
            };
            FormStyler.StyleButton(btnViewResults, Color.FromArgb(40, 167, 69));
            btnViewResults.Click += btnViewResults_Click;
            this.Controls.Add(btnViewResults);


            btnViewOwnTests = new Button
            {
                Text = "Мои тесты",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 240)
            };
            FormStyler.StyleButton(btnViewOwnTests, Color.FromArgb(255, 193, 7));
            btnViewOwnTests.Click += btnViewOwnTests_Click;
            this.Controls.Add(btnViewOwnTests);

            btnLogout = new Button
            {
                Text = "Выйти",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 300)
            };
            FormStyler.StyleButton(btnLogout, Color.FromArgb(220, 53, 69));
            btnLogout.Click += btnLogout_Click;
            this.Controls.Add(btnLogout);

            // Изменен интерфейс кнопки - 2025-01-XX
            btnCreateTask = new Button
            {
                Text = "Создать задание",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 360) // под кнопкой "Выйти"
            };
            FormStyler.StyleButton(btnCreateTask, Color.FromArgb(40, 167, 69));
            btnCreateTask.Click += (s, e) => new CreateTaskForm().ShowDialog();
            this.Controls.Add(btnCreateTask);

            btnReviewTasks = new Button
            {
                Text = "Проверить задания",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(elementWidth, elementHeight),
                Location = new Point(centerX, 420)
            };
            FormStyler.StyleButton(btnReviewTasks, Color.FromArgb(102, 51, 153)); // фиолетовый
            btnReviewTasks.Click += (s, e) => new ReviewTasksForm().ShowDialog();
            this.Controls.Add(btnReviewTasks);
        }
    }
}