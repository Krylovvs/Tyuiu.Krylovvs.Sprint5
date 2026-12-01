//using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint5;



namespace Tyuiu.Krylovvs.Sprint5.Task0.V23.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task0V23
    {
        public string SaveToFileTextData(int x)
        {
            string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
            double Res = ((1 + Math.Pow(x, 3)) / Math.Pow(x, 2));
            File.WriteAllText(Path, Res.ToString());
            return Path; 
        }

    }
}