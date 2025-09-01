using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace InterLogis.OrderRepository.Models;

[Table("Customer")]
public partial class Customer
{
    [Key]
    public long Id { get; set; }

    [StringLength(100)]
    public string? Name { get; set; }

    [StringLength(100)]
    public string? LastName { get; set; }

    public long? DocumentTypeId { get; set; }

    [StringLength(50)]
    public string? Document { get; set; }

    public DateOnly? Birthdate { get; set; }

    [StringLength(100)]
    public string? Code { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<CustomerEmail> CustomerEmails { get; set; } = new List<CustomerEmail>();

    [InverseProperty("Customer")]
    public virtual ICollection<CustomerPhone> CustomerPhones { get; set; } = new List<CustomerPhone>();

    [ForeignKey("DocumentTypeId")]
    [InverseProperty("Customers")]
    public virtual DocumentType? DocumentType { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
