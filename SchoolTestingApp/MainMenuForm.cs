using System;
using System.Drawing;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public partial class MainMenuForm : StyledForm
    {
        private Label lblWelcome;
        private Button btnTakeTest;
        private Button btnHistory;
        private Button btnLogout;
        public MainMenuForm()
        {
            ApplyModernStyle();
        }

        private void btnTakeTest_Click(object sender, EventArgs e)
        {
            var testListForm = new TestListForm();
            testListForm.ShowDialog();
        }
        private void btnHistory_Click(object sender, EventArgs e)
        {
            var historyForm = new HistoryForm();
            historyForm.ShowDialog();
        }

        private Button btnSubmitTask;

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FadeOut();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Application.Exit();
            base.OnFormClosed(e);
        }
        private void ApplyModernStyle()
        {
            this.Size = new Size(500, 450); // увеличим высоту

            // Вычисляем центр по X
            int centerX = (this.Width - 250) / 2;

            lblWelcome = new Label
            {
                Text = $"Добро пожаловать, {StudentSession.FullName}!",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(100, 50),
                Size = new Size(300, 40)
            };
            FormStyler.StyleLabel(lblWelcome);
            this.Controls.Add(lblWelcome);

            btnTakeTest = new Button
            {
                Text = "Пройти тест",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(centerX, 130)
            };
            FormStyler.StyleButton(btnTakeTest, Color.FromArgb(0, 123, 255));
            btnTakeTest.Click += btnTakeTest_Click;
            this.Controls.Add(btnTakeTest);

            btnHistory = new Button
            {
                Text = "Моя история",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(centerX, 190)
            };
            FormStyler.StyleButton(btnHistory, Color.FromArgb(40, 167, 69));
            btnHistory.Click += btnHistory_Click;
            this.Controls.Add(btnHistory);

            btnSubmitTask = new Button
            {
                Text = "Сдать задание",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(centerX, 250)
            };
            FormStyler.StyleButton(btnSubmitTask, Color.FromArgb(40, 167, 69));
            btnSubmitTask.Click += (s, e) => new SubmitTaskForm().ShowDialog();
            this.Controls.Add(btnSubmitTask);

            btnLogout = new Button
            {
                Text = "Выйти",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(250, 40),
                Location = new Point(centerX, 310)
            };
            FormStyler.StyleButton(btnLogout, Color.FromArgb(220, 53, 69));
            btnLogout.Click += btnLogout_Click;
            this.Controls.Add(btnLogout);
        }
    }
}