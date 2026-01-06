using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ScheduledOrderMaster
    {
        [Key]
        public int ScheduledOrderID { get; set; }

        [Required]
        public int TemplateID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public string ScheduleType { get; set; }   // weekly / monthly

        public string? ScheduleDays { get; set; }   // JSON string

        public string? ScheduleDates { get; set; }  // JSON string

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? Occurrences { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsPaused { get; set; } = false;

        public DateTime? NextOrderDate { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
