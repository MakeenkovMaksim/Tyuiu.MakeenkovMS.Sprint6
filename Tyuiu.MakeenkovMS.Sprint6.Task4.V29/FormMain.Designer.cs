namespace Tyuiu.MakeenkovMS.Sprint6.Task4.V29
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
            groupBoxInput = new GroupBox();
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelStop = new Label();
            textBoxStop = new TextBox();
            groupBoxOutput = new GroupBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone = new Button();
            buttonSave = new Button();
            buttonHelp = new Button();

            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            groupBoxCondition.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();

            groupBoxCondition.Controls.Add(labelConditionText);
            groupBoxCondition.Location = new Point(12, 12);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(340, 125);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";

            labelConditionText.Location = new Point(10, 20);
            labelConditionText.Name = "labelConditionText";
            labelConditionText.Size = new Size(320, 98);
            labelConditionText.TabIndex = 0;
            labelConditionText.Text =
                "Протабулировать функцию F(x) = (2x - 3) / (cos(x) - 2x) + 5x - 6 на [-5; 5] с шагом 1. " +
                "При делении на ноль вернуть 0. Округлить до 2 знаков. " +
                "Вывести в textBox, построить график и сохранить в OutPutFileTask4V29.txt.";

            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxStart);
            groupBoxInput.Controls.Add(labelStop);
            groupBoxInput.Controls.Add(textBoxStop);
            groupBoxInput.Location = new Point(362, 12);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(255, 72);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";

            labelStart.AutoSize = true;
            labelStart.Location = new Point(12, 20);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(76, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага:";

            textBoxStart.Location = new Point(12, 40);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(105, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";

            labelStop.AutoSize = true;
            labelStop.Location = new Point(132, 20);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(81, 15);
            labelStop.TabIndex = 2;
            labelStop.Text = "Конец шага:";

            textBoxStop.Location = new Point(132, 40);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(105, 23);
            textBoxStop.TabIndex = 3;
            textBoxStop.Text = "5";

            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Controls.Add(chartFunction);
            groupBoxOutput.Location = new Point(12, 145);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(875, 285);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод";

            labelResult.AutoSize = true;
            labelResult.Location = new Point(12, 20);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(46, 15);
            labelResult.TabIndex = 0;
            labelResult.Text = "Вывод:";

            textBoxResult.Location = new Point(12, 40);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(135, 232);
            textBoxResult.TabIndex = 1;

            chartFunction.Location = new Point(160, 22);
            chartFunction.Name = "chartFunction";
            chartFunction.Size = new Size(702, 250);
            chartFunction.TabIndex = 2;

            buttonDone.BackColor = Color.ForestGreen;
            buttonDone.ForeColor = Color.White;
            buttonDone.Location = new Point(628, 22);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(82, 52);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;

            buttonSave.BackColor = Color.DodgerBlue;
            buttonSave.ForeColor = Color.White;
            buttonSave.Location = new Point(716, 22);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(82, 52);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;

            buttonHelp.BackColor = Color.DodgerBlue;
            buttonHelp.ForeColor = Color.White;
            buttonHelp.Location = new Point(804, 22);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(82, 52);
            buttonHelp.TabIndex = 5;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 442);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSave);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт #6 | Таск #4 | Вариант 29 | Макеенков М. С.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxCondition;
        private Label labelConditionText;
        private GroupBox groupBoxInput;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelStop;
        private TextBox textBoxStop;
        private GroupBox groupBoxOutput;
        private Label labelResult;
        private TextBox textBoxResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private Button buttonDone;
        private Button buttonSave;
        private Button buttonHelp;
    }
}