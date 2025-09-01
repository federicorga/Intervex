using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

[Table("Product")]
public partial class Product
{
    [Key]
    public long Id { get; set; }

    [Column("SKU")]
    [StringLength(50)]
    public string? Sku { get; set; }

    [StringLength(255)]
    public string? Descripcion { get; set; }

    public long? ProductCategoryId { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("ProductCategoryId")]
    [InverseProperty("Products")]
    public virtual ProductCategory? ProductCategory { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<ProductMetum> ProductMeta { get; set; } = new List<ProductMetum>();

    [InverseProperty("Product")]
    public virtual ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();
}
