using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.models
{
    public class OrderRequest
    {
        public string client { get; set; } = String.Empty;
        public decimal total { get; set; } = decimal.Zero;
    }
}