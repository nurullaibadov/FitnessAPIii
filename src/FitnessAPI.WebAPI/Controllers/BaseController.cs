using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class BaseController : ControllerBase
{
    protected int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    protected string CurrentUserRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    protected bool IsAdmin =>
        CurrentUserRole is "Admin" or "SuperAdmin";

    protected bool IsTrainer =>
        CurrentUserRole == "Trainer";
}
