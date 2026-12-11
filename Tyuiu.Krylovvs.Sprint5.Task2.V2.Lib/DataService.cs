//using tyuiu.cources.programming.interfaces;
using System.Globalization;
using System.Numerics;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;



namespace Tyuiu.Krylovvs.Sprint5.Task2.V2.Lib
{
    //string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";
    public class DataService : ISprint5Task2V2
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string Path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask2.csv";

            int[,] Res = new int[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (matrix[i,j] >= 0)
                    {
                        Res[i, j] = 1;
                    }
                    else
                    {
                        Res[i, j] = 0;
                    }
                }
            }
            MagicFlex(Res, Path);
            return Path;
        }



        static void MagicFlex(int[,] Mat, string filePath, string delimiter = " ")
        {

            using var Wrt = new StreamWriter(filePath, append: false, encoding: Encoding.UTF8);

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (j > 0)
                    {
                        Wrt.Write(delimiter);
                    }

                    string value = Convert.ToString(Mat[i, j], CultureInfo.InvariantCulture) ?? string.Empty;
                    Wrt.Write(Canceling(value, delimiter));
                }

                Wrt.WriteLine();
            }
        }

        static string Canceling(string field, string delimiter)
        {
            if (field.Contains('"') || field.Contains(delimiter) || field.Contains('\n') || field.Contains('\r'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }
    }
}