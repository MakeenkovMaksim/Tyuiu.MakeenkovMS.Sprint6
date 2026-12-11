using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MakeenkovMS.Sprint6.Task1.V24.Lib;

public class DataService : ISprint6Task1V24
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        int length = stopValue - startValue + 1;
        double[] valueArray = new double[length];

        for (int i = 0; i < length; i++)
        {
            int x = startValue + i;
            double denominator = x + 1.7;

            if (Math.Abs(denominator) < 1e-9)
            {
                valueArray[i] = 0.0;
            }
            else
            {
                double fx = (Math.Sin(x) / denominator) - (Math.Cos(x) * 4.0 * x) - 6.0;
                valueArray[i] = Math.Round(fx, 2);
            }
        }

        return valueArray;
    }
}