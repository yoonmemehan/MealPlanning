using Microsoft.AspNetCore.Mvc;
namespace Meals.Web.Controllers;
public class AdminAuthController : Controller
{
    public IActionResult Login() => RedirectToAction("Login", "Auth");
    [HttpPost] public IActionResult Logout() => RedirectToActionPreserveMethod("Logout", "Auth");
}
