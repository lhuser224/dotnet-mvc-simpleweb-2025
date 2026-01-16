using System;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;
using Microsoft.AspNet.Identity.EntityFramework;
using FNHouseChoreShop.Identity;
using FNHouseChoreShop.Models;
using Microsoft.Owin.Security.Google;
using Microsoft.Owin.Security;

[assembly: OwinStartup(typeof(FNHouseChoreShop.Startup))]

namespace FNHouseChoreShop
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.UseCookieAuthentication(new CookieAuthenticationOptions()
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });

            app.SetDefaultSignInAsAuthenticationType(DefaultAuthenticationTypes.ExternalCookie);
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ExternalCookie,
                AuthenticationMode = AuthenticationMode.Passive,
                CookieName = ".AspNet.ExternalCookie",
                ExpireTimeSpan = TimeSpan.FromMinutes(5),
            });

            app.UseGoogleAuthentication(new GoogleOAuth2AuthenticationOptions()
            {
                // ClientId = "removed",
                // ClientSecret = "Removed",
                CallbackPath = new PathString("/signin-google"),

                BackchannelTimeout = TimeSpan.FromSeconds(60),
                Caption = "Google",
                AuthenticationMode = AuthenticationMode.Passive,
                SignInAsAuthenticationType = DefaultAuthenticationTypes.ExternalCookie
            });

            this.CreateRolesAndUsers();
        }

        public void CreateRolesAndUsers()
        {
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new AppDbContext()));

            var userDbContext = new AppDbContext();
            var appUserStore = new AppUserStore(userDbContext);
            var userManager = new AppUserManager(appUserStore);

            if (!roleManager.RoleExists("Customer"))
            {
                var role = new IdentityRole();
                role.Name = "Customer";
                roleManager.Create(role);
            }

            if (!roleManager.RoleExists("Admin"))
            {
                var role = new IdentityRole();
                role.Name = "Admin";
                roleManager.Create(role);
            }



            if (userManager.FindByName("Admin") == null)
            {
                var user = new AppUser();
                user.UserName = "admin";
                user.Email = "admin@gmail.com";
                string userPwd = "admin123";

                var chkUser = userManager.Create(user, userPwd);
                if (chkUser.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Admin");
                }
                else if (!chkUser.Succeeded)
                {
                    var errorMessages = string.Join("; ", chkUser.Errors);
                    throw new Exception("User creation failed: " + errorMessages);
                }
            }
        }
    }
}
