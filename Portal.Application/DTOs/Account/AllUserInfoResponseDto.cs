using System;
using System.Collections.Generic;
using Portal.Application.DTOs.Profile;
using Portal.Application.UseCases.Auth.Subscriptions.GetAvailablePlans;
using Portal.Application.DTOs.Payment;
using Portal.Application.UseCases.Payment.GetPaymentTypes;

namespace Portal.Application.DTOs.Account
{
 public class AllUserInfoResponseDto
 {
 public string Email { get; set; } = string.Empty;
 public string? PhoneNumber { get; set; }
 public SubscriptionPlanDto? CurrentPlan { get; set; }
 public PaymentTypeDto? CurrentPaymentMethod { get; set; }
 public List<ProfileDto> Profiles { get; set; } = new();
 }
}
