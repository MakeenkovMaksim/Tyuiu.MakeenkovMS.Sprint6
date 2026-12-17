using Tyuiu.MakeenkovMS.Sprint6.Task4.V29.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task4.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] wait = new double[stopValue - startValue + 1];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Cos(x) - 2.0 * x;
                double val = Math.Abs(denom) < 1e-12
                    ? 0.0
                    : (2.0 * x - 3.0) / denom + 5.0 * x - 6.0;

                wait[index] = Math.Round(val, 2);
                index++;
            }

            double[] res = ds.GetMassFunction(startValue, stopValue);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}