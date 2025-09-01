using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

[Table("Currency")]
public partial class Currency
{
    [Key]
    public long Id { get; set; }

    [StringLength(10)]
    public string? Code { get; set; }

    [InverseProperty("Currency")]
    public virtual ICollection<ProductPrice> ProductPrices { get; set; } = new List<ProductPrice>();
}
