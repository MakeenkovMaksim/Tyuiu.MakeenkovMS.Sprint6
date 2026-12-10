using Tyuiu.MakeenkovMS.Sprint6.Task0.V7.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task0.V7;

public partial class FormMain : Form
{
    private readonly DataService _dataService = new();
    private readonly Font _fontBold = new("Segoe UI", 10, FontStyle.Bold);
    private readonly Font _fontRegular = new("Segoe UI", 10);

    private readonly TextBox _textBoxVarX_MMS;
    private readonly TextBox _textBoxResult_MMS;

    public FormMain()
    {
        Text = "Спринт #6 | Задание #0 | Вариант #7 | Макеенков М. С.";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(680, 400);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.White;

        AddLabel("labelConditionTitle_MMS", "Условие", 20, 18, bold: true);
        AddLabel("labelConditionText_MMS", "Вычислить значение выражения при x = 3, результат вывести в TextBox. Округлить до трёх знаков после запятой.", 20, 45, size: new Size(640, 45));
        AddLabel("labelFormula_MMS", "Формула: y = x^3 / (2 * (x + 5)^2)", 20, 95, bold: true);

        AddLabel("labelInputTitle_MMS", "Ввод данных", 20, 150, bold: true);
        AddLabel("labelVarX_MMS", "Переменная X:", 20, 180);
        _textBoxVarX_MMS = AddBox("textBoxVarX_MMS", 20, 205, 160, text: "3");

        AddLabel("labelOutputTitle_MMS", "Вывод данных", 380, 150, bold: true);
        AddLabel("labelResult_MMS", "Результат:", 380, 180);
        _textBoxResult_MMS = AddBox("textBoxResult_MMS", 380, 205, 280, readOnly: true);

        var buttonHelp_MMS = new Button
        {
            Name = "buttonHelp_MMS",
            Text = "?",
            Font = _fontBold,
            Location = new Point(380, 315),
            Size = new Size(45, 36)
        };

        var buttonExecute_MMS = new Button
        {
            Name = "buttonExecute_MMS",
            Text = "Выполнить",
            Font = _fontBold,
            Location = new Point(440, 315),
            Size = new Size(220, 36)
        };

        buttonHelp_MMS.Click += (_, _) => MessageBox.Show(
            "Спринт #6 | Задание #0 | Вариант #7\nВыполнил: Макеенков Максим Сергеевич | ПИНб-26-1",
            "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);

        buttonExecute_MMS.Click += (_, _) =>
        {
            if (!int.TryParse(_textBoxVarX_MMS.Text.Trim(), out int x))
            {
                MessageBox.Show("Введите корректное целое число.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _textBoxResult_MMS.Text = _dataService.Calculate(x).ToString();
        };

        Controls.AddRange(new Control[] { buttonHelp_MMS, buttonExecute_MMS });
    }

    private void AddLabel(string name, string text, int x, int y, bool bold = false, Size? size = null) =>
        Controls.Add(new Label
        {
            Name = name,
            Text = text,
            Font = bold ? _fontBold : _fontRegular,
            Location = new Point(x, y),
            AutoSize = size is null,
            Size = size ?? Size.Empty
        });

    private TextBox AddBox(string name, int x, int y, int width, string text = "", bool readOnly = false)
    {
        var box = new TextBox
        {
            Name = name,
            Font = _fontRegular,
            Location = new Point(x, y),
            Size = new Size(width, 27),
            Text = text,
            ReadOnly = readOnly
        };
        Controls.Add(box);
        return box;
    }
}