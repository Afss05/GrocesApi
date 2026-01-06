using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class CustomerAbsenceSchedule
    {
        [Key]
        public int CustomerId { get; set; }

        public DateTime? NotAvailableFrom { get; set; }

        [Required]
        public DateTime NotAvailableTo { get; set; }

        [Required]
        public DateTime ExpectedRequirementDate { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
