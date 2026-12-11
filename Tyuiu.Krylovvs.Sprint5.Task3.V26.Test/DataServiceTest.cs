
using Tyuiu.Krylovvs.Sprint5.Task3.V26.Lib;

namespace Tyuiu.Krylovvs.Sprint5.Task3.V26.Test
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt"
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod()
        {

            string Path = @"..\..\..\..\Tyuiu.Krylovvs.Sprint5.Task1.V5\bin\Debug\net8.0\OutPutFileTask3.bin";

            bool Expected = new FileInfo(Path).Exists;
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
