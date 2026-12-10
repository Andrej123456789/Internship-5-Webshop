using System;
using System.Collections.Generic;
using System.Text;

namespace Webshop_App.Objects
{
    public enum Status
    {
        PROCESSING,
        SENT,
        DELIVERED,
        CANCELED
    }

    public class Reservation
    {
        public Guid id { get; init; }
        public Guid user_id { get; set; }
        public List<Tuple<Guid, int>> products { get; set; }
        public int amount_of_products { get; set; }
        public double total_price { get; set; }
        public DateOnly date { get; set; }
        public Status status { get; set; }

        public Reservation(Guid user_id)
        {
            id = Guid.NewGuid();
            this.user_id = user_id;
            products = new List<Tuple<Guid, int>>();
            amount_of_products = 0;
            total_price = 0.0;
            date = DateOnly.FromDateTime(DateTime.Now);
            status = Status.PROCESSING;
        }
    }
}
