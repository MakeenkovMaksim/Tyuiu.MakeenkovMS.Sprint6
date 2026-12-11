using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MakeenkovMS.Sprint6.Task0.V7.Lib;

public class DataService : ISprint6Task0V7
{
    public double Calculate(int x)
    {
        double numerator = Math.Pow(x, 3);
        double denominator = 2 * Math.Pow(x + 5, 2);
        return Math.Round(numerator / denominator, 3);
    }
}
