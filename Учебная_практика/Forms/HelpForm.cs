using System.Windows.Forms;
using System.Drawing;

namespace Учебная_практика.Forms
{
    public partial class HelpForm : Form
    {
        public HelpForm()
        {
            InitializeComponent();
            this.Text = "Справка";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label()
            {
                Text = "1. Введите количество точек N (от 1 до 1 000 000).\n" +
                       "2. Нажмите «Рассчитать» — будет выполнен расчёт.\n" +
                       "3. Результат автоматически сохраняется в БД.\n" +
                       "4. Нажмите «Анализ» для просмотра истории.\n" +
                       "5. Нажмите «О программе» для информации об авторе.\n\n" +
                       "Параметры фиксированы: x₀=-2, y₀=0, R=3, C=-2, направление = горизонтально.",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft,
                Font = new System.Drawing.Font("Arial", 10)
            };
            this.Controls.Add(lbl);
        }
    }
}