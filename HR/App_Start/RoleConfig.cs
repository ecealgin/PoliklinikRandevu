using HR.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Linq;

namespace HR.App_Start
{
    public class RoleConfig
    {
        public static void CreateRoles()
        {
            var db = new AppDbContext();
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

            // Rolleri oluştur
            if (!roleManager.RoleExists("Admin")) 
                roleManager.Create(new IdentityRole("Admin"));

            if (!roleManager.RoleExists("Kullanici"))
                roleManager.Create(new IdentityRole("Kullanici"));

            // İlk Admin kullanıcısını oluştur
            if (!db.Users.Any(u => u.UserName == "admin@admin.com"))
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@admin.com",
                    Email = "admin@admin.com",
                    Ad = "Admin",
                    Soyad = "User"
                };
                userManager.Create(admin, "Admin123!");
                userManager.AddToRole(admin.Id, "Admin");
            }
        }
    }
}