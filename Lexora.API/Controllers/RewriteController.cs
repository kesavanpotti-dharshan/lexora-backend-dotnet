using Lexora.Application.DTOs.Request;
using Lexora.Application.Interfaces;
using Lexora.Application.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lexora.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RewriteController : ControllerBase
{
    private readonly IRewriteService _rewriteService;
    private readonly RewriteRequestValidator _validator;

    public RewriteController(IRewriteService rewriteService, RewriteRequestValidator validator)
    {
        _rewriteService = rewriteService;
        _validator = validator;
    }

    [HttpPost("rewrite")]
    public async Task<IActionResult> Rewrite([FromBody] RewriteRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            var response = await _rewriteService.RewriteAsync(userId, request);
            return Ok(new { success = true, data = response });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "");
            var history = await _rewriteService.GetHistoryAsync(userId);
            return Ok(new { success = true, data = history });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }
}