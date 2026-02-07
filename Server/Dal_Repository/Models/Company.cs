using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository.Models;

public partial class Company
{
    [Key]
    [Column("CompanyID")]
    public int CompanyId { get; set; }

    [StringLength(100)]
    public string CompanyName { get; set; } = null!;

    [InverseProperty("Company")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
