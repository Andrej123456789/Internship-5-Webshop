using System;
using System.Collections.Generic;
using System.Text;

using Webshop_App.Objects;

namespace Webshop_App.Menus
{
    public static class ProductsMenu
    {
        private static void DisplayMenu()
        {
            Console.WriteLine("1 - Prikaz svih proizvoda");
            Console.WriteLine("2 - Dodavanje proizvoda");
            Console.WriteLine("3 - Pretraživanje proizvoda");
            Console.WriteLine("4 - Povratak na prethodni izbornik");
        }

        private static void PrintProduct(Product product)
        {
            string category = product.category switch
            {
                Category.ELECTRONICS => "Elektronika",
                Category.PERIPHERAL => "Periferija",
                Category.SOFTWARE => "Softawre",
                Category.OTHER => "Ostalo"
            };

            Console.WriteLine($"[{product.id}] {product.name} | {category} | {product.price:F2} EUR | na stanju: {product.available}");
        }

        private static string UserInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        public static void ShowAllProducts(Webshop webshop)
        {
            Console.WriteLine("Proizvodi: ");
            foreach (var item in webshop.products)
            {
                PrintProduct(item);
            }

            Console.WriteLine();
        }

        private static void AddProduct(Webshop webshop)
        {
            string name = UserInput("Unesite naziv proizvoda: ");
            string category_string = UserInput("Unesite kategoriju proizvoda (Elektronika, Periferija, Software, Ostalo): ");
            string price_string = UserInput("Unesite cijenu: ");
            string available_string = UserInput("Unesite količinu na stanju: ");
            string choice = UserInput("Potvrdite odabir (y | n): ");

            if (choice.ToLower() != "y" && choice.ToLower() != "yes")
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Ime ne može biti prazno!\n");
                return;
            }

            if (string.IsNullOrEmpty(category_string))
            {
                Console.WriteLine("Kategorija ne može biti prazna!\n");
                return;
            }

            if (string.IsNullOrEmpty(price_string))
            {
                Console.WriteLine("Cijena ne može biti prazna!\n");
                return;
            }

            if (string.IsNullOrEmpty(available_string))
            {
                Console.WriteLine("Količina ne može biti prazna!\n");
                return;
            }

            Category category = category_string.ToLower() switch
            {
                "elektronika" => Category.ELECTRONICS,
                "periferija" => Category.PERIPHERAL,
                "softawre" => Category.SOFTWARE,
                _ => Category.OTHER
            };

            if (double.TryParse(price_string, out double price) == false)
            {
                Console.WriteLine("Cijena mora biti decimalan broj!\n");
                return;
            }

            if (int.TryParse(available_string, out int available) == false)
            {
                Console.WriteLine("Količina mora biti prirodan broj!\n");
                return;
            }

            Product product = new Product(name, category, price, available);
            webshop.products.Add(product);
        }

        private static void SearchProduct(Webshop webshop)
        {
            string type = UserInput("Unesite vrstu pretraživanja (1 - po nazivu | 2 - po kategoriji): ");

            if (type == "1")
            {
                string name = UserInput("Unesite vrstu pretraživanja (1 - po nazivu | 2 - po kategoriji): ");
                List<Product> products = webshop.products.Where(p => p.name == name).ToList();

                if (products.Count == 0)
                {
                    Console.WriteLine("Proizvod nije pronađen!\n");
                    return;
                }

                foreach (var item in products)
                {
                    PrintProduct(item);
                }

                Console.WriteLine();
            }

            else if (type == "2")
            {
                string category_string = UserInput("Unesite kategoriju: ");
                Category category = category_string.ToLower() switch
                {
                    "elektronika" => Category.ELECTRONICS,
                    "periferija" => Category.PERIPHERAL,
                    "softawre" => Category.SOFTWARE,
                    _ => Category.OTHER
                };

                List<Product> products = webshop.products.Where(p => p.category == category).ToList();

                if (products.Count == 0)
                {
                    Console.WriteLine("Proizvod nije pronađen!\n");
                    return;
                }

                foreach (var item in products)
                {
                    PrintProduct(item);
                }

                Console.WriteLine();
            }

            else
            {
                Console.WriteLine("Krivi odabir!\n");
                return;
            }
        }

        public static void Show(Webshop webshop)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Proizvodi izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ShowAllProducts(webshop);
                        break;

                    case "2":
                        AddProduct(webshop);
                        break;

                    case "3":
                        SearchProduct(webshop);
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Krivi unos!\n");
                        break;
                }
            }
        }
    }
}
