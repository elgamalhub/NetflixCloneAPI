using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.DTOs.Lookup;
using Portal.Domain.Entities;
using Portal.Domain.Interfaces;
using Portal.Shared.DTOs;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LookupController : ControllerBase
{
 private readonly IUnitOfWork _unitOfWork;
 public LookupController(IUnitOfWork unitOfWork)
 {
 _unitOfWork = unitOfWork;
 }

 /// <summary>
 /// Get all data usage options for playback settings
 /// </summary>
 [HttpGet("data-usage")]
 public async Task<IActionResult> GetDataUsageOptions()
 {
 var options = await _unitOfWork.DataUsageLookupRepository.GetAllAsync();
 var dtos = options.Select(x => new DataUsageLookupDto {
 Id = x.Id,
 Name = x.Name
 }).ToList();
 var response = ApiResponse<List<DataUsageLookupDto>>.Success(dtos);
 return Ok(response);
 }

 // Extend here for other lookups (fonts, text sizes, etc.)
}
