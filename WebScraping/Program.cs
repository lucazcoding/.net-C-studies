using EasyAutomationFramework;
using EasyAutomationFramework.Model;
using WebScraping.Driver;

var web = new WebScrapper();
var cardapiodaruma = web.GetData("https://pedeaqui.me/daruma");

var paramss = new ParamsDataTable("Cardapio Daruma", @"C:\dados", new List<DataTables>()
{
    new DataTables("daruma",cardapiodaruma)
});

Base.GenerateExcel(paramss);