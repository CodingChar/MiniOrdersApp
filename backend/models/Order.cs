using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;



namespace backend.models
{

    
    public class Order
    {
        public Guid ID { get;} = Guid.Empty;
        public string? client { get; set; } = string.Empty;

        public DateTime date { get;} = DateTime.MinValue;

        public decimal total { get; set; } = decimal.Zero; 

        public Order(string client,  decimal total)
        {
            this.ID = Guid.NewGuid();
            this.client = client;
            this.date = DateTime.Now;
            this.total = total;
        }
    }
}