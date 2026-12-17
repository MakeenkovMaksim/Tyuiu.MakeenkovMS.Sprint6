using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.MakeenkovMS.Sprint6.Task2.V10.Lib
{
    public class DataService : ISprint6Task2V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] valueArray = new double[length];

            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 1.0;
                double value = Math.Abs(denominator) < 1e-12
                    ? 0.0
                    : 2.0 * x - 4.0 + (2.0 * x - 1.0) / denominator;

                valueArray[index] = Math.Round(value, 2);
                index++;
            }

            return valueArray;
        }
    }
}