using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("CustomerEmail")]
public partial class CustomerEmail
{
    [Key]
    public long Id { get; set; }

    public long? CustomerId { get; set; }

    [StringLength(255)]
    public string? Email { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("CustomerEmails")]
    public virtual Customer? Customer { get; set; }
}
