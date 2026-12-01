//using tyuiu.cources.programming.interfaces;
using System.Numerics;
using tyuiu.cources.programming.interfaces.Sprint5;



namespace Tyuiu.Krylovvs.Sprint5.Task1.V5.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task1V5
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask1.txt";
            double Res = 0;
            for(int i = startValue; i < stopValue; i++)
            {
                try
                {
                    Res = 5.0d - 3.0d * i + (1.0d + Math.Sin(i) / 2 * i - 0.5);
                }
                catch
                {
                    Res = 0;
                }
                File.WriteAllText(Path, Res.ToString());
            }          
            return Path; 
        }

    }
}