using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonoToMicro.Contracts.Auth;
using MonoToMicro.User.Application.DTOs;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Domain.Exceptions;

namespace MonoToMicro.User.API.Controllers;

[ApiController]
[Route("api/users/")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet("allusers")]
    [Authorize(Policy = AuthConstants.ManageStorePolicy)]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await userService.GetAllAsync(ct));

    [HttpGet("search")]
    [Authorize(Policy = AuthConstants.ManageStorePolicy)]
    public async Task<IActionResult> Search(
        [FromQuery] string? username,
        [FromQuery] string? email,
        [FromQuery] string? phoneNumber,
        CancellationToken ct) =>
        Ok(await userService.SearchAsync(username, email, phoneNumber, ct));

    [HttpGet("by-username/{username}")]
    [Authorize]
    public async Task<IActionResult> GetByUsername(string username, CancellationToken ct)
    {
        try { return Ok(await userService.GetByUsernameAsync(username, ct)); }
        catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        try { return Ok(await userService.GetByIdAsync(id, ct)); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create(CreateUserRequest request, CancellationToken ct)
    {
        try
        {
            var created = await userService.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex) { return Conflict(new { Error = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, UpdateUserRequest request, CancellationToken ct)
    {
        try { return Ok(await userService.UpdateAsync(id, request, ct)); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { Error = ex.Message }); }
    }

    [HttpPost("{id:int}/deactivate")]
    [Authorize(Policy = AuthConstants.ManageStorePolicy)]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        try { await userService.DeactivateAsync(id, ct); return NoContent(); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthConstants.ManageStorePolicy)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try { await userService.DeleteAsync(id, ct); return NoContent(); }
        catch (UserNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
    }
}