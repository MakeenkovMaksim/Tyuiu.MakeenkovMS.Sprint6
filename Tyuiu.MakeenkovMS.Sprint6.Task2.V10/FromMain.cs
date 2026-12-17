using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MakeenkovMS.Sprint6.Task2.V10.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task2.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            ConfigureChart();
        }

        private void ConfigureChart()
        {
            chartFunction.ChartAreas.Clear();
            chartFunction.Series.Clear();

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "X";
            area.AxisY.Title = "F(X)";
            chartFunction.ChartAreas.Add(area);

            Series series = new Series("F(X)");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 2;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 6;
            chartFunction.Series.Add(series);
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                DataService ds = new DataService();
                double[] values = ds.GetMassFunction(startValue, stopValue);

                dataGridViewResult.Rows.Clear();

                if (chartFunction.Series.Count == 0)
                {
                    ConfigureChart();
                }

                Series series = chartFunction.Series[0];
                series.Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    int x = startValue + i;
                    dataGridViewResult.Rows.Add(x, values[i].ToString("F2"));
                    series.Points.AddXY(x, values[i]);
                }
            }
            catch
            {
                MessageBox.Show("Введены некорректные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт #6 | Задание #6.2 | Вариант 10\nВыполнил: Макеенков М. С. | ПИНб-26-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}