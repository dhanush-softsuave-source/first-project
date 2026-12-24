using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Exceptions;

namespace MonoToMicro.User.API.Controllers;

[ApiController]
[Authorize]
[Route("api/account")]
public class AccountController(IAccountService account, IHostEnvironment env) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetOverview(CancellationToken ct)
    {
        try { 
            return Ok(await account.GetOverviewAsync(CurrentUserId, ct)); 
        } catch (UserNotFoundException ex) { 
            return NotFound(new { Error = ex.Message }); 
        }
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req, CancellationToken ct)
    {
        try
        {
            await account.ChangePasswordAsync(CurrentUserId, req, ct);
            return Ok(new { Message = "Password changed." });
        }
        catch (UnauthorizedAccessException ex) { return BadRequest(new { Error = ex.Message }); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("set-password")]
    public async Task<IActionResult> SetPassword(SetPasswordRequest req, CancellationToken ct)
    {
        try
        {
            await account.SetPasswordAsync(CurrentUserId, req, ct);
            return Ok(new { Message = "Password set." });
        }
        catch (InvalidOperationException ex) { return Conflict(new { Error = ex.Message }); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("phone")]
    public async Task<IActionResult> AddPhoneNumber(AddPhoneNumberRequest req, CancellationToken ct)
    {
        try
        {
            var devCode = await account.RequestPhoneVerificationAsync(CurrentUserId, req, env.IsDevelopment(), ct);
            return Ok(new { Message = "Verification code sent.", DevCode = devCode });
        }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("phone/verify")]
    public async Task<IActionResult> VerifyPhoneNumber(VerifyPhoneNumberRequest req, CancellationToken ct)
    {
        try
        {
            return await account.VerifyPhoneNumberAsync(CurrentUserId, req, ct)
                ? Ok(new { Message = "Phone number verified." })
                : BadRequest(new { Error = "Invalid code or phone number." });
        }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpDelete("phone")]
    public async Task<IActionResult> RemovePhoneNumber(CancellationToken ct)
    {
        try { await account.RemovePhoneNumberAsync(CurrentUserId, ct); return NoContent(); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("2fa/enable")]
    public async Task<IActionResult> EnableTwoFactor(CancellationToken ct)
    {
        try { await account.SetTwoFactorEnabledAsync(CurrentUserId, true, ct); return Ok(new { TwoFactorEnabled = true }); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("2fa/disable")]
    public async Task<IActionResult> DisableTwoFactor(CancellationToken ct)
    {
        try { await account.SetTwoFactorEnabledAsync(CurrentUserId, false, ct); return Ok(new { TwoFactorEnabled = false }); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost("logins")]
    public async Task<IActionResult> LinkExternalLogin(LinkExternalLoginRequest req, CancellationToken ct)
    {
        try
        {
            await account.LinkExternalLoginAsync(CurrentUserId, req, ct);
            return Ok(new { Message = "External login linked." });
        }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpDelete("logins/{provider}/{providerKey}")]
    public async Task<IActionResult> RemoveExternalLogin(string provider, string providerKey, CancellationToken ct)
    {
        try { await account.RemoveExternalLoginAsync(CurrentUserId, provider, providerKey, ct); return NoContent(); }
        catch (InvalidOperationException ex) { return BadRequest(new { Error = ex.Message }); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }
}