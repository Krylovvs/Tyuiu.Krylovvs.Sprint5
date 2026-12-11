using System.IO;
using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task7.V14.Lib;

DataService Examp = new DataService();
string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task7\InPutDataFileTask7V14.txt";

string Res = Examp.LoadDataAndSave(Path);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","7"},
    {"{{VAR_NUM}}","14"},
    {"{{CONDITIONS}}","Дан файл С:\\DataSprint5\\InPutDataFileTask7V14.txt " +
    "(файл взять из архива согласно вашему варианту. Создать папку в ручную " +
    "С:\\DataSprint5\\ и скопировать в неё файл) в котором есть набор " +
    "символьных данных.Заменить все строчные латинские буквы на заглавные." +
    "Полученный результат сохранить в файл OutPutDataFileTask7V14.txt."},
    {"{{ENTER_DATA1_ARRAY}}", File.ReadAllText(Path) },
    {"{{OUT_DATA_ARRAY}}",Res }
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

