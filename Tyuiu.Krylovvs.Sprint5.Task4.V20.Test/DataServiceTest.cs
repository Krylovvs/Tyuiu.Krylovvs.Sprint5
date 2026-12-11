
using Tyuiu.Krylovvs.Sprint5.Task4.V20.Lib;

namespace Tyuiu.Krylovvs.Sprint5.Task4.V20.Test
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt"
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod()
        {

            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task4\InPutDataFileTask4V20.txt";

            bool Expected = new FileInfo(Path).Exists;
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
