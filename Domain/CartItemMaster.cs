using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class CartItemMaster
    {
        [Key]
        public int CartItemID { get; set; }

        [Required]
        public int CartID { get; set; }

        [Required]
        public int ProductVariantID { get; set; }

        [Required]
        public int ProductID { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal Price { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
