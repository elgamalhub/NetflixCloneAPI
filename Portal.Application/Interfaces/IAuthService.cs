using Portal.Application.DTOs.Auth;
using Portal.Shared.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Common.Interfaces
{
    public interface IAuthService
    {
        #region Registration & Activation
        Task<ApiResponse<RegisterResponseDto>> CreateUserAndActivationTokenAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<VerifyActivationResponseDto>> VerifyActivationTokenAsync(
            string token,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<SetPasswordResponseDto>> SetPasswordAsync(
            string token,
            string password,
            string confirmPassword,
            CancellationToken cancellationToken = default);

        // Resend activation link (optional but recommended)
        Task<ApiResponse<RegisterResponseDto>> ResendActivationLinkAsync(
            string email,
            CancellationToken cancellationToken = default);

        #endregion

        #region Forgot Password & Reset Password
        Task<ApiResponse<ForgotPasswordResponseDto>> ForgotPasswordAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<VerifyResetTokenResponseDto>> VerifyResetPasswordTokenAsync(
            string token,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<ResetPasswordResponseDto>> ResetPasswordAsync(
            string email,
            string token,
            string newPassword,
            string confirmPassword,
            CancellationToken cancellationToken = default);
        #endregion

        #region Login
        public Task<ApiResponse<LoginResponseDto>> LoginWithPasswordAsync(
            string email,
            string password,
            string? ipAddress = null,
            string? userAgent = null,
            CancellationToken cancellationToken = default,
            bool isAdminLogin = false // new flag for admin login
        );

        Task<ApiResponse<string>> RequestOtpAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<LoginResponseDto>> LoginWithOtpAsync(
            string email,
            string otpCode,
            string? ipAddress = null,
            string? userAgent = null,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<RefreshTokenResponseDto>> RefreshTokenAsync(
            string refreshToken,
            string? ipAddress = null,
            string? userAgent = null,
            CancellationToken cancellationToken = default);
        #endregion

        #region Logout
        Task<ApiResponse<object>> LogoutAsync(
            string token,
            CancellationToken cancellationToken = default);
        #endregion
    }
}


#region Old IAuthService
//using Portal.Application.DTOs.Auth;
//using Portal.Shared.DTOs;

//namespace Portal.Application.Interfaces;

//public interface IAuthService
//{
//    Task<ApiResponse<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
//    Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
//    Task<ApiResponse<VerifyOtpResponseDto>> VerifyOtpAsync(VerifyOtpRequestDto request, CancellationToken cancellationToken = default);
//    Task<ApiResponse<VerifyOtpResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
//    Task<ApiResponse<string>> SendActivationLinkAsync(SendActivationLinkRequestDto request, CancellationToken cancellationToken = default);
//}
#endregion