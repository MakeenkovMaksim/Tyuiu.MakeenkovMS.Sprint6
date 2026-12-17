using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.MakeenkovMS.Sprint6.Task5.V10.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task5.V10
{
    public partial class FormMain : Form
    {
        private readonly string _filePath = @"C:\DataSprint6\InPutDataFileTask5V10.txt";

        public FormMain()
        {
            InitializeComponent();
            ConfigureGrid();
            ConfigureChart();
        }

        private void ConfigureGrid()
        {
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.EnableHeadersVisualStyles = false;
            dataGridViewResult.RowHeadersVisible = true;
            dataGridViewResult.RowHeadersWidth = 60;
            dataGridViewResult.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewResult.RowHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.AllowUserToResizeColumns = false;
            dataGridViewResult.AllowUserToResizeRows = false;
            dataGridViewResult.AllowUserToOrderColumns = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewResult.MultiSelect = false;
            dataGridViewResult.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewResult.DefaultCellStyle.SelectionBackColor = dataGridViewResult.DefaultCellStyle.BackColor;
            dataGridViewResult.DefaultCellStyle.SelectionForeColor = dataGridViewResult.DefaultCellStyle.ForeColor;
            dataGridViewResult.SelectionChanged += DataGridViewResult_SelectionChanged;
        }

        private void DataGridViewResult_SelectionChanged(object sender, EventArgs e)
        {
            dataGridViewResult.ClearSelection();
            dataGridViewResult.CurrentCell = null;
        }

        private void ConfigureChart()
        {
            chartResult.ChartAreas.Clear();
            chartResult.Series.Clear();

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "Ось X";
            area.AxisY.Title = "Ось Y";
            area.AxisX.Minimum = 0;
            area.AxisX.Interval = 1;
            chartResult.ChartAreas.Add(area);

            Series series = new Series("Values");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.ForestGreen;
            chartResult.Series.Add(series);
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    MessageBox.Show($"Файл не найден:\n{_filePath}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataService ds = new DataService();
                double[] values = ds.LoadFromDataFile(_filePath);

                dataGridViewResult.Rows.Clear();
                dataGridViewResult.Columns.Clear();

                int colIndex = dataGridViewResult.Columns.Add("ColValue", "Значение");
                dataGridViewResult.Columns[colIndex].Width = 95;
                dataGridViewResult.Columns[colIndex].Resizable = DataGridViewTriState.False;
                dataGridViewResult.Columns[colIndex].SortMode = DataGridViewColumnSortMode.NotSortable;

                if (chartResult.Series.Count == 0 || chartResult.ChartAreas.Count == 0)
                {
                    ConfigureChart();
                }

                ChartArea area = chartResult.ChartAreas[0];
                area.AxisX.Minimum = 0;
                area.AxisX.Maximum = values.Length > 0 ? values.Length - 1 : 1;
                area.AxisX.Interval = 1;

                Series series = chartResult.Series[0];
                series.Points.Clear();

                CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");

                for (int i = 0; i < values.Length; i++)
                {
                    int rowIndex = dataGridViewResult.Rows.Add();
                    dataGridViewResult.Rows[rowIndex].HeaderCell.Value = i.ToString();
                    dataGridViewResult.Rows[rowIndex].Resizable = DataGridViewTriState.False;
                    dataGridViewResult.Rows[rowIndex].Cells[0].Value = values[i].ToString("0.###", ruCulture);
                    series.Points.AddXY(i, values[i]);
                }

                dataGridViewResult.ClearSelection();
                dataGridViewResult.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    MessageBox.Show($"Файл не найден:\n{_filePath}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = _filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт #6 | Задание #6.5 | Вариант 10\nВыполнил: Макеенков М. С. | ПИНб-26-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}