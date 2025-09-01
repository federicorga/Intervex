using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("PhoneType")]
public partial class PhoneType
{
    [Key]
    public long Id { get; set; }

    [StringLength(10)]
    public string? Code { get; set; }

    [StringLength(100)]
    public string? Description { get; set; }

    [InverseProperty("PhoneTypeNavigation")]
    public virtual ICollection<CustomerPhone> CustomerPhones { get; set; } = new List<CustomerPhone>();
}
