using CatalogModel.Models;
using CatalogModel.Models.AccountModels;
using CatalogModel.Models.LoginModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EStoreAdminSetup.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationModel> _userManager;
        //private readonly SignInManager<IdentityRole> _signInManager;
        private readonly SignInManager<ApplicationModel> _signInManager;

        public AccountController(UserManager<ApplicationModel> userManager, SignInManager<ApplicationModel> signInManager)
        //public AccountController(UserManager<ApplicationModel> userManager, SignInManager<IdentityRole> signInManager)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
        }

        [HttpGet]
        [Route("Register")]
        public IActionResult Register()
        {
            return View();
        }

        //[HttpPost]
        //[Route("Register")]
        //public IActionResult Register(RegisterModel registerModel)
        //{
        //    return View(registerModel);
        //}
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register(RegisterModel registerModel)
        {
            //ApplicationModel applicationModel = new ApplicationModel()
            //{
            //    UserName = registerModel.Email,
            //    Email = registerModel.Email,
            //};
            //var result = await this._userManager.CreateAsync(applicationModel, registerModel.Password);

            //if(result.Succeeded)
            //{
            //    await this._userManager.AddToRoleAsync(applicationModel, "User");
            //    TempData["Success"] = "Registration successful.";

            //}

            if (!ModelState.IsValid)
            {
                return View(registerModel);
            }

            var user = new ApplicationModel
            {

                FullName = registerModel.FirstName + "" + registerModel.LastName,
                Email = registerModel.Email,
                UserName = registerModel.Email,
                PhoneNumber = registerModel.PhoneNumber,
                Address = registerModel.Address
            };

            //call LDAP Account service to check whether the user is Exists or Not, it will
            //return true or false
            var registerUser = await this._userManager.CreateAsync(user, registerModel.Password);

            if (registerUser != null)
            {
                //After Successful Registration, calling a Role Adding Method
                var roleUser = await this._userManager.AddToRoleAsync(user, "User");

                //After Role Addition, we need to SignIn this User
                await this._signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("ListProducts", "Product");

            }

            foreach (var error in registerUser.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View("Register");


            //return View(registerModel);


        }
        //[Route("/")]
        [HttpGet]
        [Route("/")]
        public async Task <IActionResult> Login()
        {
            return View("~/Views/Login/Login.cshtml");
        }
        [HttpPost]
        [Route("LoginIn")]
        public async Task<IActionResult> LoginIn(LoginModels loginModels)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Login/Login.cshtml", loginModels);
            } 
            //var user = new ApplicationModel()
            //{
            //    FullName = string.Empty,
            //    Email = loginModels.EmailId,
            //    UserName = loginModels.EmailId,
            //    PhoneNumber = string.Empty,
            //    Address = string.Empty,
            //};

            //Sign in to the account
            //await _signInManager.SignInAsync(user, true);

            //Validate the password and sign in (UserName was set to Email during Register)
            var result = await _signInManager.PasswordSignInAsync(loginModels.EmailId, loginModels.Password, isPersistent: true, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return RedirectToAction("ListProducts", "Product");
            }

            ModelState.AddModelError("", "Invalid username or password.");
            return View("~/Views/Login/Login.cshtml", loginModels);
        }
        //[HttpPost]
        //[Route("LoginIn")]
        //public async Task<IActionResult> LoginIn(LoginModels loginModels)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(loginModels);
        //    }
        //    var user = new ApplicationModel()
        //    {
        //        FullName = string.Empty,
        //        Email = loginModels.EmailId,
        //        UserName = loginModels.EmailId,
        //        PhoneNumber = string.Empty,
        //        Address = string.Empty,
        //    };

        //    //Sign in to the account
        //    await _signInManager.SignInAsync(user, true);
        //    var roles = await _userManager.GetRolesAsync(user);
        //    var claims = new List<Claim>()
        //    {
        //        new Claim(ClaimTypes.UserData, user.Email),
        //        new Claim(ClaimTypes.Role, string.Join(",", roles))
        //    };

        //    return RedirectToAction("ListProducts", "Product");
        //}



        [Route("Logout")]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

    }
}
