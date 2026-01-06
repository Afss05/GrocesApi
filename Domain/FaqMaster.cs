using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class FaqMaster
    {
        [Key]
        public int FaqID { get; set; }

        public string? StoreKey { get; set; }

        [Required]
        public string Question { get; set; }

        [Required]
        public string Answer { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
