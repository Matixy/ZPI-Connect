using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ZpiConnect.Domain.Enums;

namespace ZpiConnect.Web.Infrastructure;

/// <summary>
/// Filtr akcji MVC wymuszający aktywną sesję Mock SSO oraz opcjonalnie konkretną rolę użytkownika.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class RequireMockLoginAttribute : Attribute, IActionFilter
{
    private readonly string[] _allowedRoles;

    /// <summary>
    /// Tworzy filtr wymagający zalogowania i opcjonalnie jednej z podanych ról.
    /// </summary>
    /// <param name="allowedRoles">Dozwolone nazwy ról (puste = dowolna rola).</param>
    public RequireMockLoginAttribute(params string[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    /// <inheritdoc />
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session.GetUserSession();
        if (session is null)
        {
            var returnUrl = $"{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString}";
            context.Result = new RedirectToActionResult("MockLogin", "Auth", new { returnUrl });
            return;
        }

        if (_allowedRoles.Length > 0 && !HasAllowedRole(session.PrimaryRole))
        {
            context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
        }
    }

    /// <inheritdoc />
    public void OnActionExecuted(ActionExecutedContext context)
    {
    }

    private bool HasAllowedRole(string userRole)
    {
        if (_allowedRoles.Contains(userRole))
        {
            return true;
        }

        return userRole == RoleNames.COMMISSION_CHAIR && _allowedRoles.Contains(RoleNames.COMMISSION_MEMBER);
    }
}
