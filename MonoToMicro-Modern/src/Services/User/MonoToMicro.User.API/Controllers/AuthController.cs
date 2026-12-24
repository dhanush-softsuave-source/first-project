using Microsoft.AspNetCore.Mvc;
using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Exceptions;

namespace MonoToMicro.User.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth, IHostEnvironment env) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req, CancellationToken ct)
    {
        try
        {
            var result = await auth.RegisterAsync(req, env.IsDevelopment(), ct);
            return Created(string.Empty, result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { Error = ex.Message });
        }
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] int userId, [FromQuery] string token, CancellationToken ct) =>
        await auth.ConfirmEmailAsync(userId, token, ct)
            ? Ok(new { Message = "Email confirmed." })
            : BadRequest(new { Error = "Invalid or expired token." });

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req, CancellationToken ct)
    {
        try
        {
            return Ok(await auth.LoginAsync(req, ct));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { Error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(StatusCodes.Status423Locked, new { Error = ex.Message });
        }
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest req, CancellationToken ct)
    {
        try
        {
            return Ok(await auth.RefreshAsync(req.RefreshToken, ct));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { Error = ex.Message });
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshTokenRequest req, CancellationToken ct)
    {
        await auth.LogoutAsync(req.RefreshToken, ct);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest req, CancellationToken ct)
    {
        var devToken = await auth.ForgotPasswordAsync(req, env.IsDevelopment(), ct);
        return Ok(new { Message = "If the email exists, a reset token has been sent.", DevResetToken = devToken });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest req, CancellationToken ct) =>
        await auth.ResetPasswordAsync(req, ct)
            ? Ok(new { Message = "Password reset successfully." })
            : BadRequest(new { Error = "Invalid or expired reset token." });

    [HttpPost("2fa/send")]
    public async Task<IActionResult> SendTwoFactorCode(SendTwoFactorCodeRequest req, CancellationToken ct)
    {
        try
        {
            var devCode = await auth.SendTwoFactorCodeAsync(req, env.IsDevelopment(), ct);
            return Ok(new { Message = "Verification code sent.", DevCode = devCode });
        }
        catch (UserNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
    }

    [HttpPost("2fa/verify")]
    public async Task<IActionResult> VerifyTwoFactor(VerifyTwoFactorRequest req, CancellationToken ct)
    {
        try
        {
            return Ok(await auth.VerifyTwoFactorAsync(req, ct));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { Error = ex.Message });
        }
        catch (UserNotFoundException ex)
        {
            return NotFound(new { Error = ex.Message });
        }
    }
}