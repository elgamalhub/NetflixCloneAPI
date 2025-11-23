using MediatR;
using Portal.Shared.DTOs;
using System;
using System.Collections.Generic;
using Portal.Application.DTOs.Profile;

namespace Portal.Application.UseCases.Profile.GetProfileActivity;

public class GetProfileActivityQuery : IRequest<ApiResponse<List<ProfileActivityDto>>>
{
 public Guid UserId { get; set; }
 public Guid ProfileId { get; set; }
}
