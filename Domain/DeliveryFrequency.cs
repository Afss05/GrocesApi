using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class DeliveryFrequency
    {
        [Key]
        public int DeliveryScheduleID { get; set; }

        [Required]
        public string DeliverScheduleName { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public DateTime Createdate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModifiedDatetime { get; set; }
    }
}
