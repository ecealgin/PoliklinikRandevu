using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using HR.Models;

namespace HR.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext() : base("DefaultConnection") { }

        public DbSet<Doktor> Doktorlar { get; set; }
        public DbSet<CalismaGunu> CalismaGunleri { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Pozisyon> Pozisyonlar { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Randevu>()
                .HasOptional(r => r.Kullanici)
                .WithMany()
                .HasForeignKey(r => r.UserId);
        }

        public static AppDbContext Create()
        {
            return new AppDbContext();
        }
    }
}