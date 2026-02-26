using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public static class FormStyler
    {
        public static void ApplyGradientBackground(Form form)
        {
            form.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    form.ClientRectangle,
                    Color.FromArgb(0, 77, 170),
                    Color.FromArgb(0, 170, 150),
                    90F))
                {
                    e.Graphics.FillRectangle(brush, form.ClientRectangle);
                }
            };
        }
        public static void StyleButton(Button button, Color backColor, Color foreColor = default)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = backColor;
            button.ForeColor = foreColor == default(Color) ? Color.White : foreColor;
            button.FlatAppearance.BorderSize = 0;
        }
        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.FromArgb(255, 255, 255);
        }
        public static void StyleLabel(Label label)
        {
            label.ForeColor = Color.White;
            label.BackColor = Color.Transparent;
        }
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(245, 245, 245);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dgv.GridColor = Color.FromArgb(200, 200, 200);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 77, 170);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public static void CreateTopButtons(Form form, Button btnClose, Button btnMinimize)
        {
            btnClose.Text = "✕";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.Size = new Size(30, 30);
            btnClose.Location = new Point(form.Width - 35, 5);
            StyleButton(btnClose, Color.Transparent, Color.White);
            btnClose.Click += (s, e) => form.Close();
            form.Controls.Add(btnClose);
            btnMinimize.Text = "—";
            btnMinimize.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnMinimize.Size = new Size(30, 30);
            btnMinimize.Location = new Point(form.Width - 70, 5);
            StyleButton(btnMinimize, Color.Transparent, Color.White);
            btnMinimize.Click += (s, e) => form.WindowState = FormWindowState.Minimized;
            form.Controls.Add(btnMinimize);
            form.Resize += (s, e) =>
            {
                btnClose.Location = new Point(form.Width - 35, 5);
                btnMinimize.Location = new Point(form.Width - 70, 5);
            };
        }
    }
}