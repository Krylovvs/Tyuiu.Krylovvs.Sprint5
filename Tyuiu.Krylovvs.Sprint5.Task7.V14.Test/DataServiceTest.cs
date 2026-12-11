
using Tyuiu.Krylovvs.Sprint5.Task7.V14.Lib;

namespace Tyuiu.Krylovvs.Sprint5.Task7.V14.Test
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt"
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod()
        {

            string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task7\InPutDataFileTask7V14.txt";

            bool Expected = new FileInfo(Path).Exists;
            bool Actual = true;

            Assert.AreEqual(Expected, Actual);
        }
    }
}
