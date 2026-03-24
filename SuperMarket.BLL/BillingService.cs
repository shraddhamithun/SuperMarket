using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace SuperMarket.BLL
{
    public class BillingService
    {
        private readonly DBHelper _dal;

        public BillingService(DBHelper dal)
        {
            _dal = dal;
        }

        public decimal CalculateTotal(List<CartItem> cart)
        {
            return cart.Sum(x => x.Total);
        }

        public int SaveBill(List<CartItem> cart)
        {
            decimal totalAmount = CalculateTotal(cart);

            int billId = _dal.InsertBill(totalAmount);

            foreach (var item in cart)
            {
                _dal.InsertBillItem(billId, item.ProductId, item.Qty, item.Price);
                _dal.UpdateStock(item.ProductId, item.Qty);
            }

            return billId;
        }
    }
}
