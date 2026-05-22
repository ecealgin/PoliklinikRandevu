using System.Collections.Generic;

namespace HR.Models
{
    public class Uzmanlik
    {
        public int UzmanlikId { get; set; }
        public string Ad { get; set; }
        public bool IsDeleted { get; set; }

        public virtual ICollection<Doktor> Doktorlar { get; set; }
    }
}