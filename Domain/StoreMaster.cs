using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class StoreMaster
    {
        [Key]
        public int StoreID { get; set; }

        [Required]
        public string StoreKey { get; set; }

        [Required]
        public string AppName { get; set; }

        public string? Subtitle { get; set; }

        public string? PrimaryColor { get; set; }

        public string? SecondaryColor { get; set; }

        public string? LogoUrl { get; set; }

        public bool OnlinePaymentEnabled { get; set; } = true;

        public bool TemplatesEnabled { get; set; } = true;

        public bool ScheduledOrdersEnabled { get; set; } = true;

        public bool DeliveryEnabled { get; set; } = true;

        public string? Currency { get; set; } = "₹";

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}