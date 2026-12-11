using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task5.V25.Lib;

DataService Examp = new DataService();
string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task5\InPutDataFileTask5V25.txt";

double Res = Examp.LoadFromDataFile(Path);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","5"},
    {"{{VAR_NUM}}","25"},
    {"{{CONDITIONS}}","Дан файл С:\\DataSprint5\\InPutDataFileTask5V25.txt " +
    "(файл взять из архива согласно вашему варианту. \r\n\r\nСоздать папку в ручную " +
    "С:\\DataSprint5\\ и скопировать в неё файл) в котором есть набор значений. " +
    "Найти произведение всех вещественных чисел в файле. Результат округлить до " +
    "3 знаков после запятой. Полученный результат вывести на консоль. " +
    "У вещественных значений округлить до трёх знаков после запятой."},
    {"{{ENTER_DATA1_ARRAY}}", "" },
    {"{{OUT_DATA_ARRAY}}",Res.ToString() }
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

