using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

[Table("ProductPrice")]
public partial class ProductPrice
{
    [Key]
    public long Id { get; set; }

    public long? CurrencyId { get; set; }

    public long? ProductId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Price { get; set; }

    [ForeignKey("CurrencyId")]
    [InverseProperty("ProductPrices")]
    public virtual Currency? Currency { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductPrices")]
    public virtual Product? Product { get; set; }
}
