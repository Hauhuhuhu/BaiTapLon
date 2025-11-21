using ECommerceWeb.Data;
using ECommerceWeb.Models.ViewModels;
using ECommerceWeb.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWeb.Areas.User.Controllers
{
    [Area("User")]
    public class CheckoutController : Controller
    {
        private readonly EcommerceBtlContext _db;

        public CheckoutController(EcommerceBtlContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            CheckoutVM checkoutVM = new CheckoutVM()
            {
                CartList = _db.Carts.Where(c => c.UserId == 1).Include(p => p.Product).ThenInclude(p => p.ProductImages).ToList(),
                Payment = new Payment()
            };
            return View(checkoutVM);
        }

        public async Task<IActionResult> PlaceOrder(CheckoutVM checkoutVM)
        {
            if (ModelState.IsValid)
            {
                _db.Payments.Add(checkoutVM.Payment);
                _db.SaveChanges();
                foreach (var item in checkoutVM.CartList)
                {
                    Order order = new Order()
                    {
                        OrderNo = "ORD" + DateTime.Now.Ticks,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UserId = item.UserId,
                        PaymentId = _db.Payments.OrderByDescending(p => p.PaymentId).FirstOrDefault().PaymentId,
                        OrderDate = DateTime.Now,
                        Status = "Processing",
                        IsCancel = false
                    };
                    _db.Orders.Add(order);
                }
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
