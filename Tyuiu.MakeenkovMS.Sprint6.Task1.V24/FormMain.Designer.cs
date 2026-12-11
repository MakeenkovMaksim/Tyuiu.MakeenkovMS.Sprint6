namespace Tyuiu.MakeenkovMS.Sprint6.Task1.V24;

partial class FormMain
{
    private System.ComponentModel.IContainer? components = null;

    private Label labelConditionTitle_MMS = null!;
    private Label labelConditionText_MMS = null!;
    private Label labelInputTitle_MMS = null!;
    private Label labelStartStep_MMS = null!;
    private Label labelStopStep_MMS = null!;
    private Label labelOutputTitle_MMS = null!;
    private Label labelResultTitle_MMS = null!;
    private TextBox textBoxStartStep_MMS = null!;
    private TextBox textBoxStopStep_MMS = null!;
    private TextBox textBoxResult_MMS = null!;
    private Button buttonHelp_MMS = null!;
    private Button buttonExecute_MMS = null!;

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
        components = new System.ComponentModel.Container();

        labelConditionTitle_MMS = new Label();
        labelConditionText_MMS = new Label();
        labelInputTitle_MMS = new Label();
        labelStartStep_MMS = new Label();
        labelStopStep_MMS = new Label();
        labelOutputTitle_MMS = new Label();
        labelResultTitle_MMS = new Label();
        textBoxStartStep_MMS = new TextBox();
        textBoxStopStep_MMS = new TextBox();
        textBoxResult_MMS = new TextBox();
        buttonHelp_MMS = new Button();
        buttonExecute_MMS = new Button();

        SuspendLayout();

        var fontBold = new Font("Segoe UI", 10, FontStyle.Bold);
        var fontRegular = new Font("Segoe UI", 10);
        var fontMono = new Font("Consolas", 9.5f);

        // labelConditionTitle_MMS
        labelConditionTitle_MMS.Name = "labelConditionTitle_MMS";
        labelConditionTitle_MMS.Text = "Условие";
        labelConditionTitle_MMS.Font = fontBold;
        labelConditionTitle_MMS.Location = new Point(20, 16);
        labelConditionTitle_MMS.AutoSize = true;

        // labelConditionText_MMS
        labelConditionText_MMS.Name = "labelConditionText_MMS";
        labelConditionText_MMS.Text =
            "Написать программу, которая выводит таблицу значений функции F(x) = sin(x) / (x + 1,7) - cos(x) * 4x - 6 " +
            "на диапазоне [-5; 5] с шагом 1. При делении на ноль вернуть 0. Результат вывести в TextBox, округлить до двух знаков.";
        labelConditionText_MMS.Font = fontRegular;
        labelConditionText_MMS.Location = new Point(20, 42);
        labelConditionText_MMS.Size = new Size(440, 140);

        // labelInputTitle_MMS
        labelInputTitle_MMS.Name = "labelInputTitle_MMS";
        labelInputTitle_MMS.Text = "Ввод данных";
        labelInputTitle_MMS.Font = fontBold;
        labelInputTitle_MMS.Location = new Point(20, 260);
        labelInputTitle_MMS.AutoSize = true;

        // labelStartStep_MMS
        labelStartStep_MMS.Name = "labelStartStep_MMS";
        labelStartStep_MMS.Text = "Старт шага:";
        labelStartStep_MMS.Font = fontRegular;
        labelStartStep_MMS.Location = new Point(20, 292);
        labelStartStep_MMS.AutoSize = true;

        // textBoxStartStep_MMS
        textBoxStartStep_MMS.Name = "textBoxStartStep_MMS";
        textBoxStartStep_MMS.Text = "-5";
        textBoxStartStep_MMS.Font = fontRegular;
        textBoxStartStep_MMS.Location = new Point(20, 318);
        textBoxStartStep_MMS.Size = new Size(115, 27);

        // labelStopStep_MMS
        labelStopStep_MMS.Name = "labelStopStep_MMS";
        labelStopStep_MMS.Text = "Конец шага:";
        labelStopStep_MMS.Font = fontRegular;
        labelStopStep_MMS.Location = new Point(155, 292);
        labelStopStep_MMS.AutoSize = true;

        // textBoxStopStep_MMS
        textBoxStopStep_MMS.Name = "textBoxStopStep_MMS";
        textBoxStopStep_MMS.Text = "5";
        textBoxStopStep_MMS.Font = fontRegular;
        textBoxStopStep_MMS.Location = new Point(155, 318);
        textBoxStopStep_MMS.Size = new Size(115, 27);

        // labelOutputTitle_MMS
        labelOutputTitle_MMS.Name = "labelOutputTitle_MMS";
        labelOutputTitle_MMS.Text = "Вывод данных";
        labelOutputTitle_MMS.Font = fontBold;
        labelOutputTitle_MMS.Location = new Point(510, 16);
        labelOutputTitle_MMS.AutoSize = true;

        // labelResultTitle_MMS
        labelResultTitle_MMS.Name = "labelResultTitle_MMS";
        labelResultTitle_MMS.Text = "Результат:";
        labelResultTitle_MMS.Font = fontRegular;
        labelResultTitle_MMS.Location = new Point(510, 42);
        labelResultTitle_MMS.AutoSize = true;

        // textBoxResult_MMS
        textBoxResult_MMS.Name = "textBoxResult_MMS";
        textBoxResult_MMS.Font = fontMono;
        textBoxResult_MMS.Location = new Point(510, 68);
        textBoxResult_MMS.Size = new Size(235, 420);
        textBoxResult_MMS.Multiline = true;
        textBoxResult_MMS.WordWrap = false;
        textBoxResult_MMS.ScrollBars = ScrollBars.None;
        textBoxResult_MMS.ReadOnly = true;

        // buttonHelp_MMS
        buttonHelp_MMS.Name = "buttonHelp_MMS";
        buttonHelp_MMS.Text = "Справка";
        buttonHelp_MMS.Font = fontBold;
        buttonHelp_MMS.Location = new Point(280, 450);
        buttonHelp_MMS.Size = new Size(92, 38);
        buttonHelp_MMS.Click += buttonHelp_MMS_Click;

        // buttonExecute_MMS
        buttonExecute_MMS.Name = "buttonExecute_MMS";
        buttonExecute_MMS.Text = "Выполнить";
        buttonExecute_MMS.Font = fontBold;
        buttonExecute_MMS.BackColor = Color.SeaGreen;
        buttonExecute_MMS.ForeColor = Color.White;
        buttonExecute_MMS.FlatStyle = FlatStyle.Flat;
        buttonExecute_MMS.Location = new Point(380, 450);
        buttonExecute_MMS.Size = new Size(115, 38);
        buttonExecute_MMS.Click += buttonExecute_MMS_Click;

        // FormMain
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new Size(770, 515);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;
        Text = "Спринт #6 | Таск #1 | Вариант #24 | Макеенков М. С.";

        Controls.AddRange(new Control[]
        {
            labelConditionTitle_MMS,
            labelConditionText_MMS,
            labelInputTitle_MMS,
            labelStartStep_MMS,
            textBoxStartStep_MMS,
            labelStopStep_MMS,
            textBoxStopStep_MMS,
            labelOutputTitle_MMS,
            labelResultTitle_MMS,
            textBoxResult_MMS,
            buttonHelp_MMS,
            buttonExecute_MMS
        });

        ResumeLayout(false);
        PerformLayout();
    }
}