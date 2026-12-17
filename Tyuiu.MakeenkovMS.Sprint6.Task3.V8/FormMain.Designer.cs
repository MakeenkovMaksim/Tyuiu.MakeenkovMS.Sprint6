namespace Tyuiu.MakeenkovMS.Sprint6.Task3.V8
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
            dataGridViewMatrix = new DataGridView();
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonHelp = new Button();
            buttonDone = new Button();

            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxCondition.Controls.Add(labelConditionText);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(255, 290);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";

            labelConditionText.Location = new Point(12, 24);
            labelConditionText.Name = "labelConditionText";
            labelConditionText.Size = new Size(230, 250);
            labelConditionText.TabIndex = 0;
            labelConditionText.Text =
                "Дан массив 5 на 5 элементов. Заменить четные значения в четвертой строке на 0.\n\n" +
                "-10  10  -7  19   6\n" +
                " 15 -13 -19   9   1\n" +
                "-20 -15  -6   8  -4\n" +
                " 10  18  -5   9  -6\n" +
                " 16 -10   4  15  16\n\n" +
                "Результат вывести в DataGridView.";

            dataGridViewMatrix.AllowUserToAddRows = false;
            dataGridViewMatrix.AllowUserToDeleteRows = false;
            dataGridViewMatrix.AllowUserToOrderColumns = false;
            dataGridViewMatrix.AllowUserToResizeColumns = false;
            dataGridViewMatrix.AllowUserToResizeRows = false;
            dataGridViewMatrix.BackgroundColor = SystemColors.AppWorkspace;
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewMatrix.Location = new Point(280, 18);
            dataGridViewMatrix.Name = "dataGridViewMatrix";
            dataGridViewMatrix.ReadOnly = true;
            dataGridViewMatrix.RowHeadersWidth = 40;
            dataGridViewMatrix.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewMatrix.Size = new Size(285, 284);
            dataGridViewMatrix.TabIndex = 1;

            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(580, 12);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(175, 110);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";

            labelResult.AutoSize = true;
            labelResult.Location = new Point(12, 26);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(65, 15);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";

            textBoxResult.Location = new Point(12, 48);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(150, 23);
            textBoxResult.TabIndex = 1;

            buttonHelp.Location = new Point(580, 268);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(42, 34);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;

            buttonDone.BackColor = Color.ForestGreen;
            buttonDone.ForeColor = Color.White;
            buttonDone.Location = new Point(630, 268);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(125, 34);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 315);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxOutput);
            Controls.Add(dataGridViewMatrix);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск #3 | Вариант 8 | Макеенков М. С.";
            groupBoxCondition.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).EndInit();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition;
        private Label labelConditionText;
        private DataGridView dataGridViewMatrix;
        private GroupBox groupBoxOutput;
        private Label labelResult;
        private TextBox textBoxResult;
        private Button buttonHelp;
        private Button buttonDone;
    }
}