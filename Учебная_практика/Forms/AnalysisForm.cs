using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Учебная_практика.Services;
using System.Drawing;

namespace Учебная_практика.Forms
{
    public partial class AnalysisForm : Form
    {
        private DataGridView dgv;
        private Chart chart;
        private Button btnRefresh;

        public AnalysisForm()
        {
            InitializeComponent();
            this.Text = "Анализ результатов";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            // DataGridView
            dgv = new DataGridView()
            {
                Location = new Point(10, 10),
                Size = new Size(760, 250),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            this.Controls.Add(dgv);

            // Chart (график)
            chart = new Chart()
            {
                Location = new Point(10, 270),
                Size = new Size(760, 280)
            };
            ChartArea area = new ChartArea();
            chart.ChartAreas.Add(area);
            Series series = new Series()
            {
                Name = "Погрешность",
                ChartType = SeriesChartType.Line,
                BorderWidth = 2,
                Color = System.Drawing.Color.Red
            };
            chart.Series.Add(series);
            this.Controls.Add(chart);

            // Кнопка "Обновить"
            btnRefresh = new Button()
            {
                Text = "Обновить",
                Location = new Point(10, 560),
                Width = 100
            };
            btnRefresh.Click += (s, e) => LoadData();
            this.Controls.Add(btnRefresh);

            LoadData();
        }

        private void LoadData()
        {
            var data = DatabaseHelper.LoadAllResults();
            dgv.DataSource = data;

            // Очистить график
            chart.Series["Погрешность"].Points.Clear();

            if (data.Count > 0)
            {
                int i = 1;
                foreach (var item in data)
                {
                    chart.Series["Погрешность"].Points.AddXY(i, item.Погрешность);
                    i++;
                }
            }
        }
    }
}