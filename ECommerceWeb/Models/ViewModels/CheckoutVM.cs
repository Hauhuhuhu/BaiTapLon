using ECommerceWeb.Data.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ECommerceWeb.Models.ViewModels
{
    public class CheckoutVM
    {
        [ValidateNever]
        public List<Cart> CartList { get; set; }

        [Required]
        public Payment Payment { get; set; }
    }
}
