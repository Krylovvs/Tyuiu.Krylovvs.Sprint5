using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task2.V2.Lib;

DataService Examp = new DataService();

int[,] Mat = new int[3, 3];

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write($"Элемент [{i}, {j}]: ");
        Mat[i, j] = int.Parse(Console.ReadLine()!);
    }
}

string Res = Examp.SaveToFileTextData(Mat);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","2"},
    {"{{VAR_NUM}}","2"},
    {"{{CONDITIONS}}","Дан двумерный целочисленный массив 3 на 3 элементов," +
    " заполненный значениями с клавиатуры. Заменить положительные элементы массива на 1," +
    " отрицательные на 0. Результат сохранить в файл OutPutFileTask2.csv и вывести на консоль."},
    {"{{OUT_DATA_ARRAY}}",File.ReadAllText($@"{Directory.GetCurrentDirectory()}\OutPutFileTask2.csv")}
};

Console.Title = "Спринт #5 | Выполнил: Крылов В.С. | ПИНб-26-1";
//huh
var Text = File.ReadAllText(@"..\..\..\..\Ender.txt", Encoding.UTF8);

foreach (var i in PlaceHolders)
{
    Text = Text.Replace(i.Key, i.Value);
}

Console.WriteLine(Text);
Console.ReadKey();

