using Microsoft.AspNetCore.Mvc;
using SuperMarket.BLL;
using SuperMarket.Models;
using System.Collections.Generic;
using System.Data;
using Newtonsoft.Json;

public class BillingController : Controller
{
    private readonly DBHelper _dal;
    private readonly BillingService _billingService;

    public BillingController(DBHelper dal, BillingService billingService)
    {
        _dal = dal;
        _billingService = billingService;
    }
    //public IActionResult Index()
    //{
    //    DataTable dt = _dal.GetProducts();

    //    List<Product> products = new List<Product>();

    //    foreach (DataRow row in dt.Rows)
    //    {
    //        products.Add(new Product
    //        {
    //            ProductId = Convert.ToInt32(row["ProductId"]),
    //            Name = row["Name"].ToString(),
    //            Barcode = row["Barcode"].ToString(),
    //            Price = Convert.ToDecimal(row["Price"]),
    //            Quantity = Convert.ToInt32(row["Quantity"])
    //        });
    //    }

    //    return View(products);
    //}
    public IActionResult Index(string search)
    {
        DataTable dt = _dal.GetProducts();

        List<Product> products = new List<Product>();

        foreach (DataRow row in dt.Rows)
        {
            products.Add(new Product
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Name = row["Name"].ToString(),
                Barcode = row["Barcode"].ToString(),
                Price = Convert.ToDecimal(row["Price"]),
                Quantity = Convert.ToInt32(row["Quantity"])
            });
        }

        //  Search logic
        if (!string.IsNullOrEmpty(search))
        {
            products = products
                .Where(x => x.Name.ToLower().Contains(search.ToLower())
                         || x.Barcode.Contains(search))
                .ToList();
        }

        return View(products);
    }
    public IActionResult AddToCart(int id)
    {
        List<CartItem> cart;

        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData != null)
        {
            cart = JsonConvert.DeserializeObject<List<CartItem>>(sessionData);
        }
        else
        {
            cart = new List<CartItem>();
        }

        // Product DB 
        DataTable dt = _dal.GetProducts();
        var row = dt.Select("ProductId=" + id).FirstOrDefault();

        if (row != null)
        {
            var item = new CartItem
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Name = row["Name"].ToString(),
                Price = Convert.ToDecimal(row["Price"]),
                Qty = 1
            };

            var existing = cart.FirstOrDefault(x => x.ProductId == id);

            if (existing != null)
            {
                existing.Qty++;
            }
            else
            {
                cart.Add(item);
            }
        }

        HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));

        return RedirectToAction("Index");
    }
    public IActionResult Checkout()
    {
        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData == null)
            return RedirectToAction("Index");

        var cart = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

        int billId = _billingService.SaveBill(cart);

        // session clear
        HttpContext.Session.Remove("Cart");

        return RedirectToAction("Bill", new { id = billId });
    }
    public IActionResult Bill(int id)
    {
        DataTable dt = _dal.GetBillDetails(id);

        List<BillItemViewModel> list = new List<BillItemViewModel>();

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new BillItemViewModel
            {
                Name = row["Name"].ToString(),
                Qty = Convert.ToInt32(row["Qty"]),
                Price = Convert.ToDecimal(row["Price"]),
                Total = Convert.ToDecimal(row["Total"])
            });
        }

        ViewBag.BillId = id;
        return View(list);
    }
    public IActionResult SalesReport()
    {
        DataTable dt = _dal.GetSalesReport();

        List<SalesReport> list = new List<SalesReport>();

        foreach (DataRow row in dt.Rows)
        {
            list.Add(new SalesReport
            {
                BillId = Convert.ToInt32(row["BillId"]),
                TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                CreatedDate = row["CreatedDate"] == DBNull.Value
                  ? DateTime.Now
                  : Convert.ToDateTime(row["CreatedDate"])
            });
        }

        return View(list);
    }
    [HttpPost]
    public IActionResult AddToCartBySearch(string search, int qty)
    {
        List<CartItem> cart;

        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData != null)
        {
            cart = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CartItem>>(sessionData);
        }
        else
        {
            cart = new List<CartItem>();
        }

        DataTable dt = _dal.GetProducts();

        // 🔍 search match
        var row = dt.AsEnumerable()
            .FirstOrDefault(x => x["Name"].ToString().ToLower().Contains(search.ToLower())
                              || x["Barcode"].ToString() == search);

        if (row != null)
        {
            int productId = Convert.ToInt32(row["ProductId"]);

            var existing = cart.FirstOrDefault(x => x.ProductId == productId);

            if (existing != null)
            {
                existing.Qty += qty;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    Name = row["Name"].ToString(),
                    Price = Convert.ToDecimal(row["Price"]),
                    Qty = qty
                });
            }
        }

        HttpContext.Session.SetString("Cart", Newtonsoft.Json.JsonConvert.SerializeObject(cart));

        return RedirectToAction("Index");
    }
    public JsonResult SearchProducts(string term)
    {
        DataTable dt = _dal.GetProducts();

        var result = dt.AsEnumerable()
            .Where(x => x["Name"].ToString().ToLower().Contains(term.ToLower())
                     || x["Barcode"].ToString().Contains(term))
            .Select(x => new
            {
                label = x["Name"].ToString(),   // dropdown text
                value = x["Name"].ToString(),   // selected value
                id = x["ProductId"]
            }).ToList();

        return Json(result);
    }

    public IActionResult UpdateQty(int id, string actionType)
    {
        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData != null)
        {
            var cart = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                if (actionType == "inc")
                {
                    item.Qty++;
                }
                else if (actionType == "dec")
                {
                    item.Qty--;

                    if (item.Qty <= 0)
                    {
                        cart.Remove(item);
                    }
                }
            }

            HttpContext.Session.SetString("Cart", Newtonsoft.Json.JsonConvert.SerializeObject(cart));
        }

        return RedirectToAction("Index");
    }
    public IActionResult LoadBill(int billId)
    {
        DataTable dt = _dal.GetBillDetails(billId);

        List<CartItem> cart = new List<CartItem>();

        foreach (DataRow row in dt.Rows)
        {
            cart.Add(new CartItem
            {
                ProductId = Convert.ToInt32(row["ProductId"]),
                Name = row["Name"].ToString(),
                Qty = Convert.ToInt32(row["Qty"]),
                Price = Convert.ToDecimal(row["Price"])
            });
        }
        HttpContext.Session.SetInt32("EditBillId", billId);

        HttpContext.Session.SetString("Cart", Newtonsoft.Json.JsonConvert.SerializeObject(cart));

        return RedirectToAction("Index");
    }
    public IActionResult UpdateBill()
    {
        var billId = HttpContext.Session.GetInt32("EditBillId");

        if (billId == null)
            return RedirectToAction("Index");

        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData == null)
            return RedirectToAction("Index");

        var cart = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

        decimal totalAmount = cart.Sum(x => x.Price * x.Qty);

        _dal.DeleteBillItems(billId.Value);
        _dal.UpdateBillTotal(billId.Value, totalAmount);

        foreach (var item in cart)
        {
            _dal.InsertBillItem(billId.Value, item.ProductId, item.Qty, item.Price);
        }

        HttpContext.Session.Remove("Cart");
        HttpContext.Session.Remove("EditBillId"); // optional

        return RedirectToAction("Bill", new { id = billId });
    }

    [HttpPost]
    public JsonResult UpdateQtyAjax(int id, string actionType)
    {
        var sessionData = HttpContext.Session.GetString("Cart");

        if (sessionData != null)
        {
            var cart = Newtonsoft.Json.JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                if (actionType == "inc")
                    item.Qty++;
                else if (actionType == "dec")
                {
                    item.Qty--;
                    if (item.Qty <= 0)
                        cart.Remove(item);
                }
            }

            HttpContext.Session.SetString("Cart", Newtonsoft.Json.JsonConvert.SerializeObject(cart));
        }

        return Json(new { success = true });
    }
}