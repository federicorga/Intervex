using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

[Table("ProductCategory")]
public partial class ProductCategory
{
    [Key]
    public long Id { get; set; }

    [StringLength(100)]
    public string? Description { get; set; }

    [InverseProperty("ProductCategory")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
