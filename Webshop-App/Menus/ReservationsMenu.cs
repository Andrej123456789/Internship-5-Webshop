using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Webshop_App.Objects;

namespace Webshop_App.Menus
{
    public static class ReservationsMenu
    {
        public static void DisplayMenu()
        {
            Console.WriteLine("1 - Prikaz svih naruđžbi");
            Console.WriteLine("2 - Nova naruđžba");
            Console.WriteLine("3 - Promjena statusa naruđžbe");
            Console.WriteLine("4 - Povratak na prethodni izbornik");
        }

        private static void PrintReservation(Reservation reservation, Webshop webshop)
        {
            string status = reservation.status switch
            {
                Status.PROCESSING => "U obradi",
                Status.SENT => "Poslano",
                Status.DELIVERED => "Dostavljeno",
                Status.CANCELED => "Otkazano"
            };

            User user = webshop.users.FirstOrDefault(u => u.id == reservation.user_id);
            Console.WriteLine($"[{reservation.id}] {user.name} {user.surname} | " +
                $"{reservation.amount_of_products} stavke | {reservation.total_price:F2} EUR | {reservation.date} | {status}");
        }

        private static string UserInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        private static void ShowAllReservations(Webshop webshop)
        {
            Console.WriteLine("Rezervacije: ");
            foreach (var item in webshop.reservations)
            {
                PrintReservation(item, webshop);
            }

            Console.WriteLine();
        }

        private static void AddReservation(Webshop webshop)
        {
            foreach (var item in webshop.users)
            {
                Console.WriteLine($"[{item.id}] {item.name} {item.surname} {item.birth} {item.email}");
            }

            Console.WriteLine();

            string id_string = UserInput("Unesite id korisnika: ");
            if (Guid.TryParse(id_string, out Guid user_id) == false)
            {
                Console.WriteLine("Krivi format ID-a!\n");
                return;
            }

            User user = webshop.users.FirstOrDefault(u => u.id == user_id);
            if (user == null)
            {
                Console.WriteLine("Korisnik nije pronađen!\n");
                return;
            }

            Reservation reservation = new Reservation(user_id);

            while (true)
            {
                ProductsMenu.ShowAllProducts(webshop);

                string product_string = UserInput("Unesite id proizvoda ili X za nastavak: ");
                if (product_string.ToLower() == "x")
                {
                    break;
                }

                if (Guid.TryParse(product_string, out Guid product_id) == false)
                {
                    Console.WriteLine("Krivi format ID-a!");
                    continue;
                }

                Product product = webshop.products.FirstOrDefault(p => p.id == product_id);

                string amount_string = UserInput("Unesite količinu: ");
                if (int.TryParse(amount_string, out int amount) == false)
                {
                    Console.WriteLine("Količina mora biti prirodan broj!");
                    continue;
                }

                if (product.available < amount)
                {
                    Console.WriteLine("Nema dovoljne proizvoda na stanju!");
                    continue;
                }

                string choice = UserInput("Potvrdite odabir (y | n): ");
                if (choice.ToLower() != "y" && choice.ToLower() != "yes")
                {
                    Console.WriteLine("Odustajem...\n");
                    continue;
                }

                product.available -= amount;
                reservation.products.Add(Tuple.Create(product_id, amount));

                reservation.amount_of_products += amount;
                reservation.total_price += product.price * amount;
            }

            webshop.reservations.Add(reservation);
        }

        private static void UpdateReservation(Webshop webshop)
        {
            string id_string = UserInput("Unesite id naruđžbe: ");
            if (Guid.TryParse(id_string, out Guid id) == false)
            {
                Console.WriteLine("Krivi format ID-a!\n");
                return;
            }

            Reservation reservation = webshop.reservations.FirstOrDefault(r => r.id == id);

            string status_string = UserInput("Unesite novi status naruđžbe (U obradi, Poslano, Dostavljeno, Otkazano): ");
            Status status = status_string.ToLower() switch
            {
                "u obradi" => Status.PROCESSING,
                "poslano" => Status.SENT,
                "dostavljeno" => Status.DELIVERED,
                "otkazano" => Status.CANCELED,
                _ => reservation.status
            };

            if (status == reservation.status)
            {
                Console.WriteLine("Krivi status naruđžbe odabran!\n");
                return;
            }

            string choice = UserInput("Potvrdite odabir (y | n): ");
            if (choice.ToLower() != "y" && choice.ToLower() != "yes")
            {
                Console.WriteLine("Odustajem...\n");
                return;
            }

            reservation.status = status;
            if (status == Status.CANCELED)
            {
                foreach (var item in reservation.products)
                {
                    Product product = webshop.products.FirstOrDefault(p => p.id == item.Item1);
                    product.available += item.Item2;
                }
            }
        }

        public static void Show(Webshop webshop)
        {
            while (true)
            {
                DisplayMenu();

                Console.Write("[Naruđžbe izbornik] Odabir: ");
                string userInput = Console.ReadLine();

                Console.WriteLine();

                switch (userInput)
                {
                    case "1":
                        ShowAllReservations(webshop);
                        break;

                    case "2":
                        AddReservation(webshop);
                        break;

                    case "3":
                        UpdateReservation(webshop);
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
