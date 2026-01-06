using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class OrderItemMaster
    {
        [Key]
        public int OrderItemID { get; set; }

        [Required]
        public int OrderID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int ProductVariantID { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string VariantLabel { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal Total { get; set; }

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
