using System.Globalization;
using System.Text;
using Tyuiu.MakeenkovMS.Sprint6.Task1.V24.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task1.V24;

public partial class FormMain : Form
{
    private readonly DataService _dataService = new();

    public FormMain() => InitializeComponent();

    private void buttonExecute_MMS_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(textBoxStartStep_MMS.Text.Trim(), out int startValue) ||
            !int.TryParse(textBoxStopStep_MMS.Text.Trim(), out int stopValue) ||
            startValue > stopValue)
        {
            MessageBox.Show(
                "Введите корректные целые границы диапазона (старт <= конец).",
                "Ошибка ввода",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        double[] values = _dataService.GetMassFunction(startValue, stopValue);
        var culture = CultureInfo.CurrentCulture;
        var sb = new StringBuilder();

        sb.AppendLine("+------+--------+");
        sb.AppendLine("|  X   |  f(x)  |");
        sb.AppendLine("+------+--------+");

        for (int i = 0; i < values.Length; i++)
        {
            int x = startValue + i;
            sb.AppendLine($"| {x,4} | {values[i].ToString("F2", culture),6} |");
        }

        sb.Append("+------+--------+");

        textBoxResult_MMS.WordWrap = false;
        textBoxResult_MMS.ScrollBars = ScrollBars.None;
        textBoxResult_MMS.Text = sb.ToString();
    }

    private void buttonHelp_MMS_Click(object? sender, EventArgs e) =>
        MessageBox.Show(
            "Спринт #6 | Задание #1 | Вариант #24\nВыполнил: Макеенков Максим Сергеевич | ПИНб-26-1",
            "Справка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
}