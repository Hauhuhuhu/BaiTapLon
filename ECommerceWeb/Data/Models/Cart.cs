using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;

namespace ECommerceWeb.Data.Models;

public partial class Cart
{
    [Key]
    public int CartId { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int? Quantity { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public DateTime CreatedDate { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;
}
