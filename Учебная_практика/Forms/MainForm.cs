using System;
using System.Drawing;
using System.Windows.Forms;
using Учебная_практика.Helpers;
using Учебная_практика.Models;
using Учебная_практика.Services;

// Разработано: Подсистема пользовательского интерфейса

namespace Учебная_практика.Forms
{
    public partial class MainForm : Form
    {
        private Circle circle;
        private Segment segment;
        private double exactArea;
        private double monteArea;
        private double error;
        private PointF[] points;

        // Элементы управления (создаём программно)
        private NumericUpDown nudN;
        private Button btnCalculate;
        private Button btnAnalysis;
        private Button btnAbout;
        private Button btnHelp;
        private Button btnExit;
        private Label lblResult;
        private PictureBox pictureBox;

        public MainForm()
        {
            InitializeControls();
            this.Text = "Расчёт площади сегмента круга";

            // Инициализация констант
            circle = new Circle(Constants.X0, Constants.Y0, Constants.Radius);
            segment = new Segment(circle, Constants.C, Constants.Direction);
        }

        private void InitializeControls()
        {
            // 1. NumericUpDown для N
            nudN = new NumericUpDown()
            {
                Minimum = 1,
                Maximum = 1000000,
                Value = 100,
                Increment = 100,
                Location = new Point(20, 20),
                Width = 120
            };
            this.Controls.Add(nudN);

            Label lblN = new Label() { Text = "Количество точек N:", Location = new Point(20, 0), AutoSize = true };
            this.Controls.Add(lblN);

            // 2. Кнопка "Рассчитать"
            btnCalculate = new Button()
            {
                Text = "Рассчитать",
                Location = new Point(160, 18),
                Width = 100
            };
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            // 3. Кнопка "Анализ"
            btnAnalysis = new Button()
            {
                Text = "Анализ",
                Location = new Point(280, 18),
                Width = 80
            };
            btnAnalysis.Click += (s, e) => new AnalysisForm().ShowDialog();
            this.Controls.Add(btnAnalysis);

            // 4. Кнопка "О программе"
            btnAbout = new Button()
            {
                Text = "О программе",
                Location = new Point(380, 18),
                Width = 100
            };
            btnAbout.Click += (s, e) => new AboutForm().ShowDialog();
            this.Controls.Add(btnAbout);

            // 5. Кнопка "Справка"
            btnHelp = new Button()
            {
                Text = "Справка",
                Location = new Point(480, 18),
                Width = 80
            };
            btnHelp.Click += (s, e) => new HelpForm().ShowDialog();
            this.Controls.Add(btnHelp);

            // 6. Кнопка "Выход"
            btnExit = new Button()
            {
                Text = "Выход",
                Location = new Point(580, 18),
                Width = 80
            };
            btnExit.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnExit);

            // 7. Label для вывода результатов
            lblResult = new Label()
            {
                Location = new Point(20, 60),
                AutoSize = true,
                Font = new Font("Arial", 10)
            };
            this.Controls.Add(lblResult);

            // 8. PictureBox для визуализации
            pictureBox = new PictureBox()
            {
                Location = new Point(20, 110),
                Size = new Size(640, 480),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pictureBox.Paint += PictureBox_Paint;
            this.Controls.Add(pictureBox);

            // Размер формы
            this.Size = new Size(700, 650);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            int N = (int)nudN.Value;
            if (N <= 0)
            {
                MessageBox.Show("N должно быть больше 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Аналитический расчёт
            exactArea = AnalyticalCalculator.CalculateBigSegmentArea(circle, Constants.C, Constants.Direction);

            // 2. Расчёт Монте-Карло
            monteArea = MonteCarloCalculator.CalculateBigSegmentArea(circle, Constants.C, Constants.Direction, N, out points);

            // 3. Погрешность
            error = Math.Abs(exactArea - monteArea) / exactArea * 100.0;

            // 4. Сохранение в БД
            var result = new CalculationResult()
            {
                X0 = Constants.X0,
                Y0 = Constants.Y0,
                Радиус = Constants.Radius,
                Смещение = Constants.C,
                Направление = Constants.Direction,
                КоличествоТочек = N,
                ТочнаяПлощадь = exactArea,
                ПлощадьМонтеКарло = monteArea,
                Погрешность = error
            };
            DatabaseHelper.SaveResult(result);

            // 5. Отображение результатов
            lblResult.Text = $"Точная площадь: {exactArea:F6}\n" +
                             $"Монте-Карло: {monteArea:F6}\n" +
                             $"Погрешность: {error:F4} %";

            // 6. Перерисовка графики
            pictureBox.Invalidate();
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int W = pictureBox.Width;
            int H = pictureBox.Height;

            // Масштаб: от -5 до 5 по X и Y
            float scale = Math.Min(W, H) / 11f;
            float cx = W / 2f;
            float cy = H / 2f;

            // Оси
            g.DrawLine(Pens.Black, 0, cy, W, cy);
            g.DrawLine(Pens.Black, cx, 0, cx, H);

            // Окружность
            float R = (float)(Constants.Radius * scale);
            float x0 = (float)(Constants.X0 * scale) + cx;
            float y0 = cy - (float)(Constants.Y0 * scale);
            g.DrawEllipse(Pens.Blue, x0 - R, y0 - R, 2 * R, 2 * R);

            // Прямая y = C
            float yC = cy - (float)(Constants.C * scale);
            g.DrawLine(Pens.Red, 0, yC, W, yC);

            // Точки Монте-Карло (если есть)
            if (points != null)
            {
                foreach (var p in points)
                {
                    float px = (float)(p.X * scale) + cx;
                    float py = cy - (float)(p.Y * scale);
                    // Цвет: если попала в сегмент — зелёная, иначе красная
                    bool hit = segment.IsPointInBigSegment(p.X, p.Y);
                    using (Brush brush = new SolidBrush(hit ? Color.Green : Color.Red))
                    {
                        g.FillEllipse(brush, px - 2, py - 2, 4, 4);
                    }
                }
            }
        }
    }
}