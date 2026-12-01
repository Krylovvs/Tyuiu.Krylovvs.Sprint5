
using Tyuiu.Krylovvs.Sprint5.Task0.V23.Lib;

namespace Tyuiu.Krylovvs.Sprint5.Task0.V23.Test
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt"
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod()
        {

            string Path = @"..\..\..\..\Tyuiu.Krylovvs.Sprint5.Task0.V23\bin\Debug\net8.0\OutPutFileTask0.txt";

            DataService ds = new DataService();

            bool Expected = new FileInfo(Path).Exists;
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
