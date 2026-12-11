
using Tyuiu.Krylovvs.Sprint5.Task5.V25.Lib;

namespace Tyuiu.Krylovvs.Sprint5.Task5.V25.Test
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt"
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod()
        {

            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task5\InPutDataFileTask5V25.txt";

            bool Expected = new FileInfo(Path).Exists;
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
