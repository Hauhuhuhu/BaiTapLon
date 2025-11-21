using ECommerceWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWeb.Areas.User.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private readonly EcommerceBtlContext _db;

        public CartViewComponent(EcommerceBtlContext context) => _db = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cartItems = _db.Carts.Include(c => c.Product).ThenInclude(p => p.ProductImages).Where(c => c.UserId == 1).ToList();
            return View(cartItems);
        }
    }
}
