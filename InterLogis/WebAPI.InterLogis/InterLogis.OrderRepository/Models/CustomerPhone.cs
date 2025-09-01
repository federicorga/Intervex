using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("CustomerPhone")]
public partial class CustomerPhone
{
    [Key]
    public long Id { get; set; }

    public long? CustomerId { get; set; }

    public long? PhoneType { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("CustomerPhones")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("PhoneType")]
    [InverseProperty("CustomerPhones")]
    public virtual PhoneType? PhoneTypeNavigation { get; set; }
}
