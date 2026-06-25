using System.Windows.Forms;
using System.Drawing;

namespace Учебная_практика.Forms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            this.Text = "О программе";
            this.Size = new Size(300, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label()
            {
                Text = "Расчёт площади сегмента круга\n" +
                       "Метод Монте-Карло\n\n" +
                       "Автор: Никишин Никита\n" +
                       "Вариант 11\n" +
                       "Группа: 090207-9о-пр-23/1",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(lbl);
        }
    }
}