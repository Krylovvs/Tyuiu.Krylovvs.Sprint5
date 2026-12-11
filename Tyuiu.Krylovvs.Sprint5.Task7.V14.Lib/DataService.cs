//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
using static System.Net.Mime.MediaTypeNames;



namespace Tyuiu.Krylovvs.Sprint5.Task7.V14.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task7V14
    {
        public string LoadDataAndSave(string path)
        {
            return File.ReadAllText(path).ToLower();
        }
    }
}