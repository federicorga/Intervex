using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("Order")]
public partial class Order
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string? Number { get; set; }

    public long? OrderTypeId { get; set; }

    public long? OrderStatusId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long? CustomerId { get; set; }

    public long? CurrencyId { get; set; }

    [ForeignKey("CurrencyId")]
    [InverseProperty("Orders")]
    public virtual Currency? Currency { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Orders")]
    public virtual Customer? Customer { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<OrderDelivery> OrderDeliveries { get; set; } = new List<OrderDelivery>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    [InverseProperty("Order")]
    public virtual ICollection<OrderMetum> OrderMeta { get; set; } = new List<OrderMetum>();

    [ForeignKey("OrderStatusId")]
    [InverseProperty("Orders")]
    public virtual OrderStatus? OrderStatus { get; set; }

    [ForeignKey("OrderTypeId")]
    [InverseProperty("Orders")]
    public virtual OrderType? OrderType { get; set; }
}
