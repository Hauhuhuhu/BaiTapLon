using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace ECommerceWeb.Data.Models;

public partial class Payment
{
    [Key]
    public int PaymentId { get; set; }

    [Required(ErrorMessage = "Nhập tên đê")]
    [DisplayName("Họ và tên")]
    public string? Name { get; set; }

    [ValidateNever]
    public string? CardNo { get; set; }

    [ValidateNever]
    public string? ExpiryDate { get; set; }

    [ValidateNever]
    public int? CvvNo { get; set; }

    [Required(ErrorMessage = "Nhập địa chỉ đê")]
    [DisplayName("Địa chỉ")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Nhập số điện thoại đê")]
    [DisplayName("Số điện thoại")]
    public string? Mobile { get; set; }

    [Required(ErrorMessage = "Nhập email đê")]
    [DisplayName("Email")]
    [EmailAddress]
    public string? Email { get; set; }

    [ValidateNever]
    public string? PaymentMode { get; set; }

    [ValidateNever]
    public string? DeliveryMode { get; set; }

    [ValidateNever]
    [DisplayName("Ghi chú")]
    public string? Note { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
