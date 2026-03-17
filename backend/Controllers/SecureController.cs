using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using backend.Services;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SecureController : ControllerBase
{
    private readonly IKeycloakService _keycloakService;

    public SecureController(IKeycloakService keycloakService)
    {
        _keycloakService = keycloakService;
    }

    [HttpGet("user-info")]
    public IActionResult GetUserInfo()
    {
        var user = HttpContext.User;
        return Ok(new
        {
            Message = "Successfully authenticated via Keycloak PKCE",
            Username = user.Identity?.Name,
            Email = user.FindFirst(ClaimTypes.Email)?.Value,
            Roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value),
            Claims = user.Claims.Select(c => new { c.Type, c.Value })
        });
    }

    [HttpGet("admin-data")]
    public async Task<IActionResult> GetAdminData()
    {
        // Demonstrate Machine-to-Machine flow via mTLS
        try 
        {
            var machineToken = await _keycloakService.GetMachineTokenAsync();
            
            return Ok(new
            {
                Source = "Backend-to-Keycloak mTLS Flow",
                SystemTokenPreview = machineToken.Substring(0, 20) + "...",
                ProtectedInternalData = "This data is only visible because the backend successfully identified itself to Keycloak via mTLS."
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Error = "mTLS Token Exchange failed", Details = ex.Message });
        }
    }
}
