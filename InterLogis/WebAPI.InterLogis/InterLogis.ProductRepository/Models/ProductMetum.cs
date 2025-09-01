using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.ProductRepository.Models;

public partial class ProductMetum
{
    [Key]
    public long Id { get; set; }

    public long? ProductId { get; set; }

    public long? ProductMetaKeyId { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [StringLength(255)]
    public string? Value { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProductMeta")]
    public virtual Product? Product { get; set; }

    [ForeignKey("ProductMetaKeyId")]
    [InverseProperty("ProductMeta")]
    public virtual ProductMetaKey? ProductMetaKey { get; set; }
}
