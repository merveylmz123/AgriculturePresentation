using AgriculturePresentation.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AgriculturePresentation.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            UserEditViewModel userEditViewModel = new UserEditViewModel();
            userEditViewModel.Mail = values.Email;
            userEditViewModel.Phone = values.PhoneNumber;
            return View(userEditViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserEditViewModel p)
        {
            if (!ModelState.IsValid)
            {
                return View(p);
            }

            var values = await _userManager.FindByNameAsync(User.Identity.Name);

            if (p.Password == p.ConfirmPassword)
            {
                values.Email = p.Mail;
                values.PhoneNumber = p.Phone;

                if (!string.IsNullOrEmpty(p.Password))
                {
                    values.PasswordHash = _userManager.PasswordHasher.HashPassword(values, p.Password);
                }

                var result = await _userManager.UpdateAsync(values);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Login");
                }
            }
            else
            {
                ModelState.AddModelError("ConfirmPassword", "Şifreler uyuşmuyor.");
            }
            return View(p);
        }
    }
}
