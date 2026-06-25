using System;
using System.Drawing;
using System.Windows.Forms;

namespace Учебная_практика.Forms
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(400, 300);
            this.BackColor = Color.LightBlue;

            Label lblTitle = new Label()
            {
                Text = "Расчёт площади сегмента\nМетод Монте-Карло",
                Font = new Font("Arial", 18, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);

            Label lblInfo = new Label()
            {
                Text = "Автор: Никишин\nВариант 11",
                Font = new Font("Arial", 12),
                ForeColor = Color.Black,
                AutoSize = false,
                Dock = DockStyle.Bottom,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblInfo);

            // Автозакрытие через 3 секунды
            Timer timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) => { timer.Stop(); this.Close(); };
            timer.Start();
        }
    }
}