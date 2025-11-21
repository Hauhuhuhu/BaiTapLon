using ECommerceWeb.Data;
using ECommerceWeb.Data.Models;
using ECommerceWeb.Function;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Signing;
using X.PagedList.Extensions;

namespace ECommerceWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CheckoutController : Controller
    {
        private readonly EcommerceBtlContext _db;

        public CheckoutController(EcommerceBtlContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string searchText, int? page)
        {
            var pageSize = 10;
            if (page == null)
            {
                page = 1;
            }
            var pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            IEnumerable<Payment> itemList = _db.Payments.Include(p => p.Orders).ThenInclude(o => o.Product).OrderByDescending(x => x.PaymentId);
            if (!string.IsNullOrEmpty(searchText))
            {
                itemList = itemList.Where(x => x.Name.ToLower().Contains(searchText.ToLower()) || x.PaymentId.ToString().ToLower().Contains(searchText.ToLower()));
            }
            return View(itemList.ToPagedList(pageIndex, pageSize));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var payment = await _db.Payments.Include(p => p.Orders).ThenInclude(o => o.Product).FirstOrDefaultAsync(x => x.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id != null)
            {
                Payment? paymentFromDb = _db.Payments.Include(u => u.Orders).FirstOrDefault(u => u.PaymentId == id);
                if (paymentFromDb != null)
                {
                    _db.Payments.Remove(paymentFromDb);
                    _db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false });
            }
            return NotFound();
        }

        public async Task<IActionResult> DeleteAll(string ids)
        {
            if (!string.IsNullOrEmpty(ids))
            {
                var items = ids.Split(',');
                if (items != null && items.Any())
                {
                    foreach (var item in items)
                    {
                        Payment? paymentFromDb = _db.Payments.Include(u => u.Orders).FirstOrDefault(u => u.PaymentId == int.Parse(item));
                        _db.Payments.Remove(paymentFromDb);
                        _db.SaveChanges();
                    }
                }
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}
