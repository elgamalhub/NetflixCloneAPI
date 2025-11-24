using MediatR;
using System.Collections.Generic;

namespace Portal.Application.Queries.Lookup
{
 public class GetLookupsByTypeQuery : IRequest<List<LookupDto>>
 {
 public string Type { get; set; } = string.Empty;
 }

 public class LookupDto
 {
 public Guid Id { get; set; }
 public string NameAr { get; set; } = string.Empty;
 public string NameEn { get; set; } = string.Empty;
 public string Type { get; set; } = string.Empty; // Add Type property
 }
}
