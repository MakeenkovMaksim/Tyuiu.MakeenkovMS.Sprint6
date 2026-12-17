namespace Tyuiu.MakeenkovMS.Sprint6.Task2.V10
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
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            dataGridViewResult = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnF = new DataGridViewTextBoxColumn();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            buttonHelp = new Button();
            buttonDone = new Button();

            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            groupBoxInput.SuspendLayout();
            SuspendLayout();

            groupBoxCondition.Controls.Add(labelConditionText);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(440, 220);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";

            labelConditionText.Location = new Point(12, 24);
            labelConditionText.Name = "labelConditionText";
            labelConditionText.Size = new Size(416, 180);
            labelConditionText.TabIndex = 0;
            labelConditionText.Text =
                "Протабулировать функцию F(x) = 2x - 4 + (2x - 1) / (sin(x) + 1) на заданном диапазоне [-5; 5] с шагом 1. " +
                "Произвести проверку деления на ноль (при делении на ноль вернуть 0). " +
                "Значения занести в DataGridView и округлить до двух знаков после запятой.";

            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(dataGridViewResult);
            groupBoxOutput.Controls.Add(chartFunction);
            groupBoxOutput.Location = new Point(468, 12);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(540, 315);
            groupBoxOutput.TabIndex = 1;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            labelResult.AutoSize = true;
            labelResult.Location = new Point(14, 22);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(65, 15);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";

            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnF });
            dataGridViewResult.Location = new Point(14, 42);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.Size = new Size(190, 255);
            dataGridViewResult.TabIndex = 1;

            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            ColumnX.Width = 80;

            ColumnF.HeaderText = "F(X)";
            ColumnF.Name = "ColumnF";
            ColumnF.Width = 95;

            chartFunction.Location = new Point(214, 42);
            chartFunction.Name = "chartFunction";
            chartFunction.Size = new Size(312, 255);
            chartFunction.TabIndex = 2;

            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(12, 245);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(265, 82);
            groupBoxInput.TabIndex = 2;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";

            labelStart.AutoSize = true;
            labelStart.Location = new Point(12, 22);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(76, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага:";

            textBoxStart.Location = new Point(12, 42);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(105, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";

            labelStop.AutoSize = true;
            labelStop.Location = new Point(135, 22);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(81, 15);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец шага:";

            textBoxStop.Location = new Point(135, 42);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(105, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";

            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.ForeColor = Color.White;
            buttonHelp.Location = new Point(288, 255);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(78, 72);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;

            buttonDone.BackColor = Color.ForestGreen;
            buttonDone.ForeColor = Color.White;
            buttonDone.Location = new Point(374, 255);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(78, 72);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 340);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск #2 | Вариант 10 | Макеенков М. С.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition;
        private Label labelConditionText;
        private GroupBox groupBoxOutput;
        private Label labelResult;
        private DataGridView dataGridViewResult;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnF;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelStop;
        private TextBox textBoxStop;
        private Button buttonHelp;
        private Button buttonDone;
    }
}