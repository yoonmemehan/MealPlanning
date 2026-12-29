using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Domain.Admin;
using SmartCateenManagement.Model.Admin;
using SmartCateenManagement.Model.Auth;

namespace SmartCateenManagement.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("employee")]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
    {
        var result = await _accountService.CreateEmployeeAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("kitchen")]
    public async Task<IActionResult> CreateKitchen([FromBody] CreateKitchenRequest request)
    {
        var result = await _accountService.CreateKitchenAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{userId:int}/status")]
    public async Task<IActionResult> SetStatus(int userId, [FromBody] ToggleAccountStatusRequest request)
    {
        var result = await _accountService.SetAccountStatusAsync(userId, request.IsActive);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers([FromQuery] string? role = null)
    {
        var result = await _accountService.GetUsersAsync(role);
        return Ok(result);
    }

    [HttpGet("external-customers")]
    public async Task<IActionResult> GetExternalCustomers()
    {
        var result = await _accountService.GetUsersAsync(UserRoles.External);
        return Ok(result);
    }
}
