using System;
using System.Collections.Generic;
using System.Text;

namespace SuperMarket.BLL
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Qty { get; set; }

        public decimal Total => Price * Qty;
    }
}
