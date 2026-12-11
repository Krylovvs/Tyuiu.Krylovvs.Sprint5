using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task4.V20.Lib;

DataService Examp = new DataService();
string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task4\InPutDataFileTask4V20.txt";

double Res = Examp.LoadFromDataFile(Path);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","4"},
    {"{{VAR_NUM}}","20"},
    {"{{CONDITIONS}}","Дан файл С:\\DataSprint5\\InPutDataFileTask4V0.txt " +
    "(файл взять из архива согласно вашему варианту. Создать папку в ручную " +
    "С:\\DataSprint5\\ и скопировать в неё файл) в котором есть вещественное значение." +
    " Прочитать значение из файла и подставить вместо Х в формуле "},
    {"{{ENTER_DATA1_ARRAY}}", "x = 3,78" },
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

