using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task0.V23.Lib;

DataService Examp = new DataService();
string Res = Examp.SaveToFileTextData(3);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","0"},
    {"{{VAR_NUM}}","23"},
    {"{{CONDITIONS}}","Дано выражение, вычислить его значение при x = 3," +
    "результат сохранить в текстовый файл OutPutFileTask0.txt и вывести на консоль." +
    "Округлить до трёх знаков после запятой."},
    {"{{OUT_DATA_ARRAY}}",Res}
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

