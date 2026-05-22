using Microsoft.AspNet.Identity.EntityFramework;

namespace HR.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
    }
}