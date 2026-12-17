using Tyuiu.MakeenkovMS.Sprint6.Task5.V10.Lib;

namespace Tyuiu.MakeenkovMS.Sprint6.Task5.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = @"C:\DataSprint6\InPutDataFileTask5V10.txt";
            FileInfo fileInfo = new FileInfo(path);
            Assert.IsTrue(fileInfo.Exists);

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);

            Assert.IsNotNull(res);
            Assert.IsTrue(res.Length > 0);
        }
    }
}