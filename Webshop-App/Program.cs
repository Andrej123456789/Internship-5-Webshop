using Webshop_App.Menus;

namespace Webshop_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Webshop webshop = new Webshop();
            webshop.GenerateMockData();

            Console.WriteLine("Webshop");
            MainMenu.Show(webshop);
        }
    }
}
