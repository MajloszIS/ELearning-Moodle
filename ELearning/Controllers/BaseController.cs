using ELearning.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ELearning.Controllers
{
    // Wspólna część kontrolerów dla zalogowanych: kto jest zalogowany i jaką ma rolę
    [Authorize]
    public abstract class BaseController : Controller
    {
        protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        protected bool IsAdmin => User.IsInRole(AppRoles.Admin);
        protected bool IsTeacher => User.IsInRole(AppRoles.Teacher);
    }
}
