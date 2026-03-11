using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrgCar.DataPrg.Repository;
using PrgCar.Models;
using PrgCar.Services;

namespace PrgCar.Controllers
{
    public class AccountController : Controller
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> roleManager;
        public AccountController(UserManager<ApplicationUser> _userManager, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager)
        {
            signInManager = _signInManager;
            userManager = _userManager;
            roleManager = _roleManager;
        }
        public async Task<IActionResult> Register(VM_ApplicationUser user)
        {
            if (roleManager.Roles.Select(x => x.Name).Count() == 0)
            {
                List<string> roles = new List<string>() { "admin", "customer" };
                foreach (var x in roles)
                {
                    if (await roleManager.FindByNameAsync(x) == null)
                    {
                        IdentityRole role = new IdentityRole(x);
                        await roleManager.CreateAsync(role);
                    }
                }
                if (await userManager.FindByNameAsync("admin@gmail.com") == null)
                {
                    ApplicationUser adminuser = new ApplicationUser
                    {
                        UserName = "admin@gmail.com",
                        Email = "admin@gmail.com",
                        EmailConfirmed = true,
                        Name_Family="مدیر سایت"
                    };
                    await userManager.CreateAsync(adminuser, "pP=-0987");
                    await userManager.AddToRoleAsync(adminuser, "admin");
                }
            }

            ApplicationUser newuser = new ApplicationUser()
            {
                Name_Family = user.NameFamily,
                Email = user.EmailUser,
                UserName = user.EmailUser,
                PhoneNumber=user.Phone
            };
            // If the user registers successfully, he will display a message
            var result = await userManager.CreateAsync(newuser, user.Pass);
            if (result.Succeeded)
            {
                TempData["DataLogin"] = DataString.massegesData(1);
                String Token = await userManager.GenerateEmailConfirmationTokenAsync(newuser);
                string href = Url.Action("ConfermEmail", "Account", new { id = newuser.Id, token = Token }, Request.Scheme);
                String EmailBody = $"سلام {newuser.Name_Family} لطفا برای تایید ایمیل خود روی 'تایید' کلیک کنید" +
                    $"<br/>  <a href={href}> تایید</a>";
                try
                {
                    ConfirmEmail.sendEmail(newuser.Email, "تایید ایمیل", EmailBody);
                }
                catch
                {
                    TempData["DataLogin"] = DataString.massegesData(5);
                }

            }
            else if (result.ToString() == "Failed : DuplicateUserName")
                TempData["DataLogin"] = DataString.massegesData(2);
            else
                TempData["DataLogin"] = DataString.massegesData(8);
            return RedirectToAction("Index", "home");
        }
        public IActionResult Login2(string resultUrl)
        {
            TempData["checkLogin"] = true;
            return RedirectToAction("Index", "home");
        }
        public async Task<IActionResult> Login(String Email_username, String Password,
            bool RememberPassword = false)
        {
            var user = await userManager.FindByEmailAsync(Email_username);
            if (user != null)
            {
                if (await userManager.IsEmailConfirmedAsync(user) == false)
                {
                    TempData["DataLogin"] = DataString.massegesData(4);
                    return RedirectToAction("Index", "home");
                }
                var result = await signInManager.PasswordSignInAsync
                    (Email_username, Password, RememberPassword, true);

                if (result.Succeeded)
                {
                    if (user.UserName == "admin@gmail.com")
                        return RedirectToAction("Index", "AdminManeger");

                    HttpContext.Session.SetString("_*nameUser*_", user.Name_Family);
                    TempData["name_user_login"] = user.Name_Family;
                    TempData["Email_user_login"] = user.Email;
                }
                else if (result.IsLockedOut)
                {
                    user.CountLockOut++;
                    await userManager.UpdateAsync(user);
                    if (user.CountLockOut > 4)
                    {
                        TempData["DataLogin"] = DataString.massegesData(7);
                        user.LockoutEnd = DateTime.Now.AddMinutes(1);
                    }
                    else
                        TempData["DataLogin"] = DataString.massegesData(6);
                }
                else
                {
                    TempData["DataLogin"] = DataString.massegesData(0);
                }
            }
            else
                TempData["DataLogin"] = DataString.massegesData(9);
            return RedirectToAction("Index", "home");
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "home");
        }

        public async Task<IActionResult> ConfermEmail(String id, string token)
        {
            var user = await userManager.FindByIdAsync(id);
            var result = await userManager.ConfirmEmailAsync(user, token);
            TempData["DataLogin"] = (result.Succeeded) ?
                DataString.massegesData(3) :
                DataString.massegesData(4);
            return RedirectToAction("Index", "home");
        }
    }
}