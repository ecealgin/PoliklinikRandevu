using System;

namespace HR.Models
{
    public class CalismaGunu
    {
        public int CalismaGunuId { get; set; }
        public int DoktorId { get; set; }
        public DayOfWeek Gun { get; set; }
        public TimeSpan BaslangicSaat { get; set; }
        public TimeSpan BitisSaat { get; set; }
        public int RandevuSuresi { get; set; }

        public virtual Doktor Doktor { get; set; }
    }
}