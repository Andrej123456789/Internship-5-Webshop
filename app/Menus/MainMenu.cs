using System;
using System.Collections.Generic;
using System.Text;

namespace Webshop_App.Menus
{
    public static class MainMenu
    {
        public static void DisplayMenu()
        {
            Console.WriteLine("1 - Proizvodi");
            Console.WriteLine("2 - Naruđžbe");
            Console.WriteLine("3 - Izlaz iz programa");
        }

        public static void Show(Webshop webshop)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Glavni izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ProductsMenu.Show(webshop);
                        break;

                    case "2":
                        ReservationsMenu.Show(webshop);
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }
    }
}
