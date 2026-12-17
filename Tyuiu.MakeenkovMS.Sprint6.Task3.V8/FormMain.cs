using Tyuiu.MakeenkovMS.Sprint6.Task3.V8.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task3.V8
{
    public partial class FormMain : Form
    {
        private readonly int[,] _matrix = new int[,]
        {
            { -10,  10,  -7, 19,  6 },
            {  15, -13, -19,  9,  1 },
            { -20, -15,  -6,  8, -4 },
            {  10,  18,  -5,  9, -6 },
            {  16, -10,   4, 15, 16 }
        };

        public FormMain()
        {
            InitializeComponent();
            ConfigureGrid();
            LoadMatrixToGrid(_matrix);
        }

        private void ConfigureGrid()
        {
            dataGridViewMatrix.ReadOnly = true;
            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.AllowUserToDeleteRows = false;
            dataGridViewMatrix.AllowUserToResizeColumns = false;
            dataGridViewMatrix.AllowUserToResizeRows = false;
            dataGridViewMatrix.AllowUserToOrderColumns = false;
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewMatrix.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewMatrix.MultiSelect = false;
            dataGridViewMatrix.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridViewMatrix.DefaultCellStyle.SelectionBackColor = dataGridViewMatrix.DefaultCellStyle.BackColor;
            dataGridViewMatrix.DefaultCellStyle.SelectionForeColor = dataGridViewMatrix.DefaultCellStyle.ForeColor;
            dataGridViewMatrix.SelectionChanged += DataGridViewMatrix_SelectionChanged;
        }

        private void DataGridViewMatrix_SelectionChanged(object sender, EventArgs e)
        {
            dataGridViewMatrix.ClearSelection();
            dataGridViewMatrix.CurrentCell = null;
        }

        private void LoadMatrixToGrid(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dataGridViewMatrix.Rows.Clear();
            dataGridViewMatrix.Columns.Clear();

            for (int j = 0; j < cols; j++)
            {
                int colIndex = dataGridViewMatrix.Columns.Add($"Col{j}", (j + 1).ToString());
                dataGridViewMatrix.Columns[colIndex].Width = 45;
                dataGridViewMatrix.Columns[colIndex].Resizable = DataGridViewTriState.False;
                dataGridViewMatrix.Columns[colIndex].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            for (int i = 0; i < rows; i++)
            {
                int rowIndex = dataGridViewMatrix.Rows.Add();
                dataGridViewMatrix.Rows[rowIndex].HeaderCell.Value = (i + 1).ToString();
                dataGridViewMatrix.Rows[rowIndex].Resizable = DataGridViewTriState.False;

                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix.Rows[rowIndex].Cells[j].Value = matrix[i, j];
                }
            }

            dataGridViewMatrix.ClearSelection();
            dataGridViewMatrix.CurrentCell = null;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int[,] res = ds.Calculate(_matrix);
            LoadMatrixToGrid(res);
            textBoxResult.Text = "Готово";
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт #6 | Задание #6.3 | Вариант 8\nВыполнил: Макеенков М. С. | ПИНб-26-1",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}