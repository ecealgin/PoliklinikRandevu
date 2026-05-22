using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(HR.Startup))]

namespace HR
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.CreatePerOwinContext(HR.Models.AppDbContext.Create);
            app.CreatePerOwinContext<HR.Models.AppUserManager>(HR.Models.AppUserManager.Create);
            app.UseCookieAuthentication(new Microsoft.Owin.Security.Cookies.CookieAuthenticationOptions
            {
                AuthenticationType = Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/Account/Login")
            });
        }
    }
}