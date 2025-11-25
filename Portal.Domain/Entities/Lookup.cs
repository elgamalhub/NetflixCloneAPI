using System;

namespace Portal.Domain.Entities
{
 public class Lookup
 {
 public Guid Id { get; set; }
 public string NameAr { get; set; } = string.Empty;
 public string NameEn { get; set; } = string.Empty;
 public string Type { get; set; } = string.Empty;
 }
}
