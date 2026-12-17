using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MakeenkovMS.Sprint6.Task4.V29.Lib
{
    public class DataService : ISprint6Task4V29
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] valueArray = new double[length];

            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2.0 * x;
                double value = Math.Abs(denominator) < 1e-12
                    ? 0.0
                    : (2.0 * x - 3.0) / denominator + 5.0 * x - 6.0;

                valueArray[index] = Math.Round(value, 2);
                index++;
            }

            return valueArray;
        }
    }
}