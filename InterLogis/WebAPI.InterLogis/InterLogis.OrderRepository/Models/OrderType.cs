using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("OrderType")]
public partial class OrderType
{
    [Key]
    public long Id { get; set; }

    [StringLength(100)]
    public string? Description { get; set; }

    [InverseProperty("OrderType")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
