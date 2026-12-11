//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;



namespace Tyuiu.Krylovvs.Sprint5.Task3.V26.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task3V26
    {
        public string SaveToFileTextData(int x)
        {
            string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask3.bin";

            double Res = Math.Round(0.7 * Math.Pow(x,3) + 1.52 * Math.Pow(x, 2), 3);

            File.WriteAllText(Path, Res.ToString());

            return Path;
        }
    }
}