using System;
using System.Collections.Generic;
using System.Text;

namespace Webshop_App.Objects
{
    public enum Category
    {
        ELECTRONICS,
        PERIPHERAL,
        SOFTWARE,
        OTHER
    };

    public class Product
    {
        public Guid id { get; init; }
        public string name { get; set; }
        public Category category { get; set; }
        public double price;
        public int available;

        public Product(string name, Category category, double price, int available)
        {
            id = Guid.NewGuid();
            this.name = name;
            this.category = category;
            this.price = price;
            this.available = available;
        }
    }
}
