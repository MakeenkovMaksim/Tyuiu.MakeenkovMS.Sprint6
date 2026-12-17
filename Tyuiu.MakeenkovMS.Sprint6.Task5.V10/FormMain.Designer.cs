namespace Tyuiu.MakeenkovMS.Sprint6.Task5.V10
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxCondition = new GroupBox();
            labelConditionText = new Label();
            buttonDone = new Button();
            buttonOpenFile = new Button();
            buttonHelp = new Button();
            groupBoxOutput = new GroupBox();
            dataGridViewResult = new DataGridView();
            chartResult = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartResult).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxCondition.Controls.Add(labelConditionText);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(495, 76);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";

            labelConditionText.Location = new Point(10, 20);
            labelConditionText.Name = "labelConditionText";
            labelConditionText.Size = new Size(475, 48);
            labelConditionText.TabIndex = 0;
            labelConditionText.Text =
                "Прочитать данные из файла InPutFileTask5V10.txt. Вывести в dataGridView все числа, не равные 0. " +
                "Построить диаграмму по этим значениям. Вещественные значения округлить до трёх знаков после запятой.";

            buttonDone.BackColor = Color.ForestGreen;
            buttonDone.ForeColor = Color.White;
            buttonDone.Location = new Point(522, 16);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(105, 68);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;

            buttonOpenFile.BackColor = Color.RoyalBlue;
            buttonOpenFile.ForeColor = Color.White;
            buttonOpenFile.Location = new Point(635, 16);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(105, 68);
            buttonOpenFile.TabIndex = 2;
            buttonOpenFile.Text = "Открыть файл";
            buttonOpenFile.UseVisualStyleBackColor = false;
            buttonOpenFile.Click += buttonOpenFile_Click;

            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.ForeColor = Color.White;
            buttonHelp.Location = new Point(748, 16);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(105, 68);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;

            groupBoxOutput.Controls.Add(dataGridViewResult);
            groupBoxOutput.Controls.Add(chartResult);
            groupBoxOutput.Location = new Point(12, 98);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(841, 355);
            groupBoxOutput.TabIndex = 4;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.AllowUserToOrderColumns = false;
            dataGridViewResult.AllowUserToResizeColumns = false;
            dataGridViewResult.AllowUserToResizeRows = false;
            dataGridViewResult.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewResult.Location = new Point(14, 24);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = true;
            dataGridViewResult.RowHeadersWidth = 60;
            dataGridViewResult.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewResult.Size = new Size(175, 316);
            dataGridViewResult.TabIndex = 0;

            chartResult.Location = new Point(202, 24);
            chartResult.Name = "chartResult";
            chartResult.Size = new Size(625, 316);
            chartResult.TabIndex = 1;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 465);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonHelp);
            Controls.Add(buttonOpenFile);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск #5 | Вариант 10 | Макеенков М. С.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartResult).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition;
        private Label labelConditionText;
        private Button buttonDone;
        private Button buttonOpenFile;
        private Button buttonHelp;
        private GroupBox groupBoxOutput;
        private DataGridView dataGridViewResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult;
    }
}