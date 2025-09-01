using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("DocumentType")]
public partial class DocumentType
{
    [Key]
    public long Id { get; set; }

    [StringLength(10)]
    public string? Code { get; set; }

    [StringLength(100)]
    public string? Description { get; set; }

    [InverseProperty("DocumentType")]
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
