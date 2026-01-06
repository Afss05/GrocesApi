using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class PaymentModeMaster
    {
        [Key]
        public int PaymentModeID { get; set; }

        [Required]
        public string PaymentMode { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
