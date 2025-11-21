using Microsoft.AspNetCore.Mvc;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Entities;
using SchoolClinicApp.Integration.SchoolClinicIntegration.Services;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILoginService _loginService;

    public AuthController(ILoginService loginService)
    {
        _loginService = loginService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            return BadRequest("Email and password are required");

        try
        {
            var result = await _loginService.LoginAsync(request);

            if (result == null || string.IsNullOrEmpty(result.Token))
                return Unauthorized("Invalid credentials");

            return Ok(result);
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out successfully" });
    }
}