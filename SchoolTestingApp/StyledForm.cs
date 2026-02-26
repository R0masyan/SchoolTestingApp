using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolTestingApp
{
    public class StyledForm : Form
    {
        protected Button btnClose = new Button();
        protected Button btnMinimize = new Button();
        public StyledForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Opacity = 0;

            FormStyler.ApplyGradientBackground(this);

            FormStyler.CreateTopButtons(this, btnClose, btnMinimize);

            this.Shown += (s, e) => FadeIn();
        }
        protected void FadeIn()
        {
            this.Opacity = 0;
            Timer fadeInTimer = new Timer();
            fadeInTimer.Interval = 10;
            fadeInTimer.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                {
                    this.Opacity += 0.05;
                }
                else
                {
                    fadeInTimer.Stop();
                    fadeInTimer.Dispose();
                }
            };
            fadeInTimer.Start();
        }
        protected void FadeOut()
        {
            this.Opacity = 1;
            Timer fadeOutTimer = new Timer();
            fadeOutTimer.Interval = 20;
            fadeOutTimer.Tick += (s, e) =>
            {
                if (this.Opacity > 0)
                {
                    this.Opacity -= 0.05;
                }
                else
                {
                    fadeOutTimer.Stop();
                    fadeOutTimer.Dispose();
                    this.Hide();
                }
            };
            fadeOutTimer.Start();
        }
        protected int CenterX(int elementWidth)
        {
            return (this.Width - elementWidth) / 2;
        }
    }
}