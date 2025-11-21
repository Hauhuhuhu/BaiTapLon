using ECommerceWeb.Data;
using Microsoft.AspNetCore.Mvc;
using ECommerceWeb.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWeb.Areas.User.Controllers
{
    [Area("User")]
    public class CartController : Controller
    {
        EcommerceBtlContext _db;

        public CartController(EcommerceBtlContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var cartList = _db.Carts.Where(c => c.UserId == 1).Include(c => c.Product).ThenInclude(p => p.ProductImages).ToList();
            return View(cartList);
        }

        public async Task<IActionResult> AddToCart(int? productId, int quantity = 1)
        {
            if (productId != 0 && productId != null)
            {
                var item = _db.Carts.Where(c => c.UserId == 1).SingleOrDefault(c => c.ProductId == productId);
                if (item != null)
                {
                    item.Quantity = quantity;
                    _db.Carts.Update(item);
                }
                else
                {
                    Cart cart = new Cart
                    {
                        ProductId = productId ?? 0,
                        Quantity = quantity,
                        UserId = 1,
                        CreatedDate = DateTime.Now
                    };
                    _db.Carts.Add(cart);
                }
                _db.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        public async Task<IActionResult> RemoveCart(int? Id)
        {
            var item = await _db.Carts.FindAsync(Id);
            if (item != null)
            {
                _db.Carts.Remove(item);
                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return NotFound();
        }
    }
}
