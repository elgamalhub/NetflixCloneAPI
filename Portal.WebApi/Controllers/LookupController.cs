using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.DTOs.Lookup;
using Portal.Application.Queries.Lookup;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using Portal.Shared.DTOs;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Portal.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous] // Make lookup endpoints publicly accessible
public class LookupController : ControllerBase
{
 private readonly IMediator _mediator;
 private readonly IUnitOfWork _unitOfWork;
 private readonly AppDbContext _dbContext;
 public LookupController(IMediator mediator, IUnitOfWork unitOfWork, AppDbContext dbContext)
 {
 _mediator = mediator;
 _unitOfWork = unitOfWork;
 _dbContext = dbContext;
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

 [HttpGet]
 public async Task<IActionResult> GetAllLookups(CancellationToken cancellationToken)
 {
 var lookups = await _mediator.Send(new GetAllLookupsQuery(), cancellationToken);
 return Ok(ApiResponse<List<LookupDto>>.Success(lookups));
 }

 [HttpGet("type/{type}")]
 public async Task<IActionResult> GetLookupsByType(string type, CancellationToken cancellationToken)
 {
 var lookups = await _mediator.Send(new GetLookupsByTypeQuery { Type = type }, cancellationToken);
 return Ok(ApiResponse<List<LookupDto>>.Success(lookups));
 }
}
