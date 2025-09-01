using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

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

    [InverseProperty("Product")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
