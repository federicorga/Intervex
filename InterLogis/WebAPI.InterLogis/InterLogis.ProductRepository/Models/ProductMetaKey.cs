using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

[Table("ProductMetaKey")]
public partial class ProductMetaKey
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    [InverseProperty("ProductMetaKey")]
    public virtual ICollection<ProductMetum> ProductMeta { get; set; } = new List<ProductMetum>();
}
