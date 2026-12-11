//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
using static System.Net.Mime.MediaTypeNames;



namespace Tyuiu.Krylovvs.Sprint5.Task5.V25.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task5V25
    {
        public double LoadFromDataFile(string path)
        {
            //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask3.bin";

            string Steal = File.ReadAllText(path);

            Steal.Replace(".", ",");

            string[] Arra = Steal.Split(' ' , StringSplitOptions.RemoveEmptyEntries);

            //double x = Convert.ToDouble(Steal.Replace(".", ","));

            double Res = 1;

            foreach (var huh in Arra)
            {
                if (double.TryParse(huh, NumberStyles.Float, CultureInfo.InvariantCulture, out double Num))
                {
                    Res *= Num;
                }
            }

            return Res;
        }
    }
}