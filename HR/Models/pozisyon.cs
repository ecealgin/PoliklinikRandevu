using System.Collections.Generic;

namespace HR.Models
{
    public class Pozisyon
    {
        public int PozisyonId { get; set; }
        public string Ad { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<Doktor> Doktorlar { get; set; }
    }
}