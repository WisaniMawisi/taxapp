using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace TaxApp.API.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected Guid CurrentUserId
    {
        get
        {
            var sub = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? User.FindFirst("sub")?.Value;

            if (Guid.TryParse(sub, out var id)) return id;

            throw new UnauthorizedAccessException("User ID claim missing");
        }
    }
}