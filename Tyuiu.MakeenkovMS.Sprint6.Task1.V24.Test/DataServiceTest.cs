using Tyuiu.MakeenkovMS.Sprint6.Task1.V24.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task1.V24.Test;

[TestClass]
public sealed class DataServiceTest
{
    [TestMethod]
    public void ValidGetMassFunction()
    {
        DataService ds = new();

        int startValue = -5;
        int stopValue = 5;

        double[] res = ds.GetMassFunction(startValue, stopValue);

        Assert.AreEqual(11, res.Length);
        Assert.AreEqual(-0.04, res[0]);
    }
}