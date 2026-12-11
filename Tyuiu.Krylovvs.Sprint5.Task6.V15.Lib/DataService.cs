//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
using static System.Net.Mime.MediaTypeNames;



namespace Tyuiu.Krylovvs.Sprint5.Task6.V15.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task6V15
    {
        public int LoadFromDataFile(string path)
        {
            //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask3.bin";

            string Steal = File.ReadAllText(path).Replace(".", " ");

            string[] Arra = Steal.Split(' ' , StringSplitOptions.RemoveEmptyEntries);

            //double x = Convert.ToDouble(Steal.Replace(".", ","));

            int Res = 0;

            foreach (var huh in Arra)
            {
                if (Regex.IsMatch(huh, @"^\p{IsCyrillic}+$"))
                {
                    Res++;
                }
            }

            return Res;
        }
    }
}