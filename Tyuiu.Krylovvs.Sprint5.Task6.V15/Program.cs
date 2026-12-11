using System.Text;
using Tyuiu.Krylovvs.Sprint5.Task6.V15.Lib;

DataService Examp = new DataService();
string Path = @"..\..\..\..\tyuiu.cources.programming.interfaces.dll\Sprint5Task6\InPutDataFileTask6V15.txt";

 int Res = Examp.LoadFromDataFile(Path);

Dictionary<string, string> PlaceHolders = new Dictionary<string, string>
{
    {"{{THEME_PLACEHOLD}}","Класс File"},
    {"{{QUEST_NUM}}","6"},
    {"{{VAR_NUM}}","15"},
    {"{{CONDITIONS}}","Дан файл С:\\DataSprint5\\InPutDataFileTask6V15.txt" +
    " (файл взять из архива согласно вашему варианту. Создать папку в ручную " +
    "С:\\DataSprint5\\ и скопировать в неё файл) в котором есть набор символьных данных." +
    " Найти количество русских слов в заданной строке."},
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

