using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceWeb.Data.Models;

public partial class Order
{
    [Key]
    public int OrderDetailsId { get; set; }

    [Required]
    public string? OrderNo { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Required]
    public int? Quantity { get; set; }

    [Required]
    public int UserId { get; set; }

    public string? Status { get; set; }

    [Required]
    public int PaymentId { get; set; }

    [Required]
    public DateTime OrderDate { get; set; }

    [Required]
    public bool IsCancel { get; set; } = false;

    [ForeignKey("PaymentId")]
    public virtual Payment Payment { get; set; } = null!;

    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;
}
