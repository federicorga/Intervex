using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("OrderMetaKey")]
public partial class OrderMetaKey
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    [InverseProperty("OrderMetaKey")]
    public virtual ICollection<OrderMetum> OrderMeta { get; set; } = new List<OrderMetum>();
}
