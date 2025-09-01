using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

public partial class OrderMetum
{
    [Key]
    public long Id { get; set; }

    public long? OrderId { get; set; }

    public long? OrderMetaKeyId { get; set; }

    [StringLength(50)]
    public string? Code { get; set; }

    [StringLength(255)]
    public string? Value { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderMeta")]
    public virtual Order? Order { get; set; }

    [ForeignKey("OrderMetaKeyId")]
    [InverseProperty("OrderMeta")]
    public virtual OrderMetaKey? OrderMetaKey { get; set; }
}
