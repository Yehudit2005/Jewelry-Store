using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository.Models;

public partial class PurchaseDetail
{
    [Key]
    [Column("DetailID")]
    public int DetailId { get; set; }

    [Column("PurchaseID")]
    public int PurchaseId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("PurchaseDetails")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("PurchaseId")]
    [InverseProperty("PurchaseDetails")]
    public virtual Purchase Purchase { get; set; } = null!;
}