using System;

namespace HR.Models
{
    public class Randevu
    {
        public int RandevuId { get; set; }
        public int DoktorId { get; set; }
        public string UserId { get; set; }
        public DateTime RandevuTarihi { get; set; }
        public TimeSpan Saat { get; set; }
        public string Durum { get; set; }
        public string IptalNedeni { get; set; }
        public string Notlar { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Doktor Doktor { get; set; }
        public virtual ApplicationUser Kullanici { get; set; }
    }
}