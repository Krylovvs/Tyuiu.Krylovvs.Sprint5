using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task3.V26.Lib;

DataService Examp = new DataService();

string Res = Examp.SaveToFileTextData(2);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","3"},
    {"{{VAR_NUM}}","26"},
    {"{{CONDITIONS}}","вычислить его значение при x = 2, " +
    "результат сохранить в бинарный файл OutPutFileTask3.bin и" +
    " вывести на консоль. Округлить до трёх знаков после запятой." },
    {"{{OUT_DATA_ARRAY}}",File.ReadAllText($@"{Directory.GetCurrentDirectory()}\OutPutFileTask3.bin")}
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

