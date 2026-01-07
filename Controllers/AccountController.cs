using FastKartMPA101.Models;
using FastKartMPA101.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastKartMPA101.Controllers
{
    public class AccountController (UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager ) : Controller
    {


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterAsync(RegisterVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var existUser = await _userManager.FindByNameAsync(vm.FullName);
            if (existUser is { })
            {
                ModelState.AddModelError("Username", "This username is already exist");
                return View(vm);
            }
            existUser = await _userManager.FindByEmailAsync(vm.EmailAdress);
            if (existUser is { })
            {
                ModelState.AddModelError(nameof(vm.EmailAdress), "This email is already exist");
                return View(vm);
            }

            AppUser newUser = new()
            {
                FullName = vm.FullName,
                Email = vm.EmailAdress,
                UserName = vm.UserName
            };
            var result = await _userManager.CreateAsync(newUser, vm.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(vm);
            }
            return Ok("ok");
        }
        public IActionResult Login()
        {
            return View();
        }

        
    }
}

