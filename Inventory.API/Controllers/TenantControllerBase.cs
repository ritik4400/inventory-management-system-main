using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers;

public abstract class TenantControllerBase : ControllerBase
{
    protected bool TryGetCompanyId(out int companyId) =>
        int.TryParse(User.FindFirstValue("CompanyId"), out companyId);

    protected UnauthorizedObjectResult MissingCompanyClaim() =>
        Unauthorized(new { error = "The authentication token does not contain a valid company." });
}
