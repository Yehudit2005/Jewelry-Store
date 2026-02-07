using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository.Models;

public partial class Purchase
{
    [Key]
    [Column("PurchaseID")]
    public int PurchaseId { get; set; }

    [Column("CustomerID")]
    public int CustomerId { get; set; }

    public DateOnly? PurchaseDate { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TotalAmount { get; set; }

    [StringLength(200)]
    public string? Note { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Purchases")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Purchase")]
    public virtual ICollection<PurchaseDetail> PurchaseDetails { get; set; } = new List<PurchaseDetail>();
}
