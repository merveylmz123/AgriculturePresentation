using AgriculturePresentation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgriculturePresentation.Controllers
{
    namespace AgriculturePresentation.Controllers
    {
        [AllowAnonymous]
        public class LoginController : Controller
        {
            private readonly SignInManager<IdentityUser> _signInManager;

            public LoginController(SignInManager<IdentityUser> signInManager)
            {
                _signInManager = signInManager;
            }

            [HttpGet]
            public IActionResult Index()
            {
                return View();
            }

            [HttpPost]
            public async Task<IActionResult> Index(LoginViewModel loginViewModel)
            {
                if (ModelState.IsValid)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        loginViewModel.username,
                        loginViewModel.password,
                        false,
                        false
                    );

                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Dashboard");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Geçersiz kullanıcı adı veya şifre.");
                    }
                }

                return View(loginViewModel);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Logout()
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Index", "Login");
            }
        }
    }

}
