//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;



namespace Tyuiu.Krylovvs.Sprint5.Task4.V20.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task4V20
    {
        public double LoadFromDataFile(string path)
        {
            //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask3.bin";

            string Steal = File.ReadAllText(path);

            double x = Convert.ToDouble(Steal.Replace(".", ","));

            double Res = Math.Pow((Math.Pow(x, 2) / Math.Sin(x)), 3);

            return Res;
        }
    }
}