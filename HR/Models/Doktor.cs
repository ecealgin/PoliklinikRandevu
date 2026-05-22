using System.Collections.Generic;

namespace HR.Models
{
    public class Doktor
    {
        public int DoktorId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Uzmanlik { get; set; }
        public int? PozisyonId { get; set; }
        public bool IsDeleted { get; set; }

        public virtual Pozisyon Pozisyon { get; set; }
        public virtual ICollection<Randevu> Randevular { get; set; }
        public virtual ICollection<CalismaGunu> CalismaGunleri { get; set; }
    }
}