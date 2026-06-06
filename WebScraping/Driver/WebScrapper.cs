using EasyAutomationFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebScraping.Model;



namespace WebScraping.Driver
{
    public class WebScrapper : Web
    {
        public void StartBrowser()
        {
            var chromeOptions = new ChromeOptions();
            chromeOptions.AddArgument("--headless");
            chromeOptions.AddArgument("--disable-gpu");
            chromeOptions.AddArgument("--no-sandbox");

            driver = new ChromeDriver(chromeOptions);
        }
        public DataTable GetData(string link)
        {
            if (driver == null)
                StartBrowser();

            var items = new List<Item>();
            Navigate(link);

            // Esperar até que o primeiro elemento esteja visível
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var elements = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.PresenceOfAllElementsLocatedBy(
                By.XPath("//div[contains(@class, 'my-8 flex flex-col gap-4 mx-3')]")));  // Ajuste do XPath com base no site

            foreach (var element in elements)
            {
                var item = new Item();
                try
                {
                    // Pegar o nome do produto
                    var titleElement = element.FindElement(By.XPath(".//p[contains(@class, 'line-clamp-2')]"));
                    item.Title = titleElement.Text.Trim();
                }
                catch
                {
                    item.Title = "Título não encontrado";
                }

                try
                {
                    // Pegar o preço
                    var priceElement = element.FindElement(By.XPath(".//span[contains(@class, 'cursor-pointer')]"));
                    item.Price = priceElement.Text.Trim();
                }
                catch
                {
                    item.Price = "Preço não encontrado";
                }

                items.Add(item);
            }

            return Base.ConvertTo(items);
        }


    }

}