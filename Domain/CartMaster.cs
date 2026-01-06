using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class CartMaster
    {
        [Key]
        public int CartID { get; set; }

        [Required]
        public int UserID { get; set; }

        public decimal DeliveryFee { get; set; } = 50.00M;

        public decimal PlatformFee { get; set; } = 10.00M;

        public decimal TaxPercentage { get; set; } = 9.00M;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
