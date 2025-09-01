using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("OrderDelivery")]
public partial class OrderDelivery
{
    [Key]
    public long Id { get; set; }

    public long? OrderId { get; set; }

    public long? CityId { get; set; }

    public long? AddressLinesId { get; set; }

    [ForeignKey("OrderId")]
    [InverseProperty("OrderDeliveries")]
    public virtual Order? Order { get; set; }
}
