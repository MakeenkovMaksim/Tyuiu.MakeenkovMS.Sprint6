using Tyuiu.MakeenkovMS.Sprint6.Task0.V7.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task0.V7.Test;

[TestClass]
public class DataServiceTest
{
    [TestMethod]
    public void CheckedCalculateValid()
    {
        var ds = new DataService();
        double actual = ds.Calculate(3);
        Assert.AreEqual(0.211, actual);
    }
}