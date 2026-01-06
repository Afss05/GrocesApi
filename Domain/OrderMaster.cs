using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class OrderMaster
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        public string OrderNumber { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public int UserAddressID { get; set; }

        [Required]
        public int PaymentModeID { get; set; }

        public string Status { get; set; } = "pending";

        public decimal ItemTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal PlatformFee { get; set; }

        public decimal Taxes { get; set; }

        public decimal GrandTotal { get; set; }

        public string? CancellationReason { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
