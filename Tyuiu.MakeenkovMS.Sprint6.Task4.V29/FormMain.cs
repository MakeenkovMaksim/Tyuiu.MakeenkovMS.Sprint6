using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MakeenkovMS.Sprint6.Task4.V29.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task4.V29
{
    public partial class FormMain : Form
    {
        private double[] _lastValues = Array.Empty<double>();
        private int _lastStartValue = -5;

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
            area.AxisX.Title = "Ось X";
            area.AxisY.Title = "Ось Y";
            chartFunction.ChartAreas.Add(area);

            Series series = new Series("F(X)");
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 2;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 5;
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

                _lastValues = values;
                _lastStartValue = startValue;

                textBoxResult.Clear();

                if (chartFunction.Series.Count == 0)
                {
                    ConfigureChart();
                }

                Series series = chartFunction.Series[0];
                series.Points.Clear();

                for (int i = 0; i < values.Length; i++)
                {
                    int x = startValue + i;
                    textBoxResult.AppendText(values[i].ToString("F2") + Environment.NewLine);
                    series.Points.AddXY(x, values[i]);
                }
            }
            catch
            {
                MessageBox.Show("Введены некорректные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_lastValues.Length == 0)
                {
                    MessageBox.Show("Сначала выполните расчёт", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OutPutFileTask4V29.txt");
                string[] lines = new string[_lastValues.Length];

                for (int i = 0; i < _lastValues.Length; i++)
                {
                    lines[i] = _lastValues[i].ToString("F2");
                }

                File.WriteAllLines(path, lines);

                DialogResult dialogResult = MessageBox.Show(
                    $"Файл {Path.GetFileName(path)} сохранен!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start("notepad.exe", path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт #6 | Задание #6.4 | Вариант 29\nВыполнил: Макеенков М. С. | ПИНб-26-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}