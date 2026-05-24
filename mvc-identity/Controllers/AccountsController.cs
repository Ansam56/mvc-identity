using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using mvc_session7.Data;
using mvc_session7.Models;
using mvc_session7.Models.ViewModel;

namespace mvc_session7.Controllers
{
    [Authorize (Roles ="admin, superAdmin")]
    public class AccountsController : Controller
    {
        //private readonly ApplicationDbContext context;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        public AccountsController( UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signinManager, RoleManager<IdentityRole>_roleManager)
        {
            //context = _context;
            userManager = _userManager;
            signInManager = _signinManager;
            roleManager = _roleManager;
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model) // view شو برجع طلع برجع RegisterViewModelاعرف النوع من ملف ال 
        {
            ApplicationUser user = new ApplicationUser() // خذ الداتا وانشئلي اوبجكت من نوع identityUser
            {
                Email = model.Email,
                PhoneNumber = model.phone,
                UserName = model.Email,
                City = model.City,
                Gender = model.Gender,
            };
            

            var result = await userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, "user"); // انه لما يسجل يعمله رول اسمه يوزر ويوجهو لتسجيل الدخول
                // هاذ الشخص منسميه authorized يعني شخص عامل تسجيل دخول بغض النظر شو الرول تبعه 
                return RedirectToAction("Login");
            }

            return View(model);

        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        //        Domain model => employee

        //Id,name,email,age

        //ViewModel => employeeVM
        //name,email


        //With database => domain model

        //With view ⇒ view model
        public IActionResult GetUsers()
        {
            // mapping from model to view model
            var users = userManager.Users.ToList();
            // اول طريقة باستخدام ال foreach 
            //List<UsersViewModel> usersVm = new List<UsersViewModel>();

            //foreach (var user in users)
            //{
            //    UsersViewModel userModel = new UsersViewModel()
            //    {
            //        // بدي اعرض بس هدول الفيلدز فعشان هيك اعملت model view 
            //        UserName = user.Email,
            //        Email = user.Email,
            //        Phone = user.PhoneNumber,
            //        City = user.City,
            //    };

            //    usersVm.Add(userModel);

            //}
            // return View(usersVm);


            // طريقة ثانية باستخدام select
            var usersViewModel = users.Select(user => new UsersViewModel
            {
                Id = user.Id,
                UserName = user.Email,
                Email = user.Email,
                Phone = user.PhoneNumber,
                City = user.City,
                Roles = userManager.GetRolesAsync(user).Result

            }).ToList();

            return View(usersViewModel);

        }
        
        public IActionResult CreateRole()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateRole(RoleViewModel model)
        {
            IdentityRole role = new IdentityRole() 
            {
                Name = model.RoleName,

            };
            var result  = await roleManager.CreateAsync(role);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(RolesList));
            }
            return View(model);

        }

        public IActionResult RolesList()
        {
            var roles = roleManager.Roles.ToList(); // جبتها من الداتا بيس 
            var rolesViewModel = roles.Select(role => new RoleViewModel // عشان اعرضهم بدي اعمل mapping 
            {
                RoleName = role.Name,
            }).ToList();

            return View(rolesViewModel);
        }

        public IActionResult EditUserRole(string id)
        {
            var viewModel = new EditUserRoleViewModel
            {
                Id = id,
                RolesList = roleManager.Roles.Select(
                    role => new SelectListItem // هون بخبره انه select options 
                    // وبال html كل option => اله value, text
                    {
                        Value = role.Id,
                        Text = role.Name

                    }
                    ).ToList(),


            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditUserRole(EditUserRoleViewModel model)
        {
                // امسك الييوزر
               //احذف جميع ال roles اللي اله
               //اضيف roles جديدة
            var user = await userManager.FindByIdAsync(model.Id); // برجعلي معلومات اليوزر اللي انا اخترته
            var currentRoles = await userManager.GetRolesAsync(user);// برجعلي الرول تبع اليوزر
            var result = await userManager.RemoveFromRolesAsync(user, currentRoles); //   احذفلي كل الرولز اللي عند هاليوزر

            var role = await roleManager.FindByIdAsync(model.SelectedRoles); // بترجعلي ال id تبع الرول وكمان ال name
            await userManager.AddToRoleAsync(user, role.Name); // ضفت الرول لليوزر


            return RedirectToAction(nameof(GetUsers));
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }

}
