using System;
using System.Collections.Generic;
using System.Text;
using Webshop_App.Objects;

namespace Webshop_App
{
    public class Webshop
    {
        public List<User> users { get; set; } = new();
        public List<Product> products { get; set; } = new();
        public List<Reservation> reservations { get; set; } = new();

        public void GenerateMockData()
        {
            // KORISNICI
            User user1 = new User("Ana", "Anic",
                new DateOnly(2000, 5, 12), "ana.anic@gmail.com");

            User user2 = new User("Marko", "Markovic",
                new DateOnly(1998, 8, 21), "marko.markovic@gmail.com");

            User user3 = new User("Ivan", "Ivic",
                new DateOnly(2001, 3, 15), "ivan.ivic@gmail.com");

            User user4 = new User("Petra", "Petric",
                new DateOnly(1999, 11, 7), "petra.petric@gmail.com");

            users.AddRange(new[] { user1, user2, user3, user4 });


            // PROIZVODI
            Product p1 = new Product("Tipkovnica K1", Category.PERIPHERAL, 49.99, 12);
            Product p2 = new Product("Mis M1", Category.PERIPHERAL, 24.99, 20);
            Product p3 = new Product("Monitor Samsung", Category.ELECTRONICS, 199.99, 5);
            Product p4 = new Product("Laptop Lenovo", Category.ELECTRONICS, 899.99, 3);
            Product p5 = new Product("Windows 11", Category.SOFTWARE, 129.99, 10);
            Product p6 = new Product("Antivirus", Category.SOFTWARE, 39.99, 0);
            Product p7 = new Product("USB kabel", Category.OTHER, 9.99, 50);
            Product p8 = new Product("Slusalice H2", Category.PERIPHERAL, 59.99, 8);

            products.AddRange(new[]
            {
                p1, p2, p3, p4, p5, p6, p7, p8
            });

            // NARUDZBE
            Reservation r1 = new Reservation(user1.id);
            r1.products.Add(new Tuple<Guid, int>(p1.id, 1));
            r1.products.Add(new Tuple<Guid, int>(p2.id, 2));
            r1.amount_of_products = 3;
            r1.total_price = p1.price + (p2.price * 2);
            r1.date = DateOnly.FromDateTime(DateTime.Today.AddDays(-9));
            r1.status = Status.DELIVERED;

            Reservation r2 = new Reservation(user2.id);
            r2.products.Add(new Tuple<Guid, int>(p3.id, 1));
            r2.products.Add(new Tuple<Guid, int>(p5.id, 1));
            r2.amount_of_products = 2;
            r2.total_price = p3.price + p5.price;
            r2.date = DateOnly.FromDateTime(DateTime.Today.AddDays(-5));
            r2.status = Status.SENT;

            Reservation r3 = new Reservation(user3.id);
            r3.products.Add(new Tuple<Guid, int>(p4.id, 1));
            r3.products.Add(new Tuple<Guid, int>(p8.id, 2));
            r3.amount_of_products = 3;
            r3.total_price = p4.price + (p8.price * 2);
            r3.date = DateOnly.FromDateTime(DateTime.Today.AddDays(-2));
            r3.status = Status.PROCESSING;

            Reservation r4 = new Reservation(user4.id);
            r4.products.Add(new Tuple<Guid, int>(p7.id, 3));
            r4.amount_of_products = 3;
            r4.total_price = p7.price * 3;
            r4.date = DateOnly.FromDateTime(DateTime.Today.AddDays(-1));
            r4.status = Status.CANCELED;

            reservations.AddRange(new[]
            {
                r1, r2, r3, r4
            });

            // USKLADIVANJE ZALIHA
            // Oduzimamo proizvode iz svih narudzbi koje nisu otkazane.
            foreach (var reservation in reservations)
            {
                if (reservation.status == Status.CANCELED)
                    continue;

                foreach (var item in reservation.products)
                {
                    Product product = products.Find(p => p.id == item.Item1);

                    if (product != null)
                        product.available -= item.Item2;
                }
            }
        }
    }
}
