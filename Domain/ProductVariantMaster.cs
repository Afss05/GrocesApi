using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductVariantMaster
    {
        [Key]
        public int ProductVariantID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public string VariantLabel { get; set; }

        public decimal Price { get; set; }

        public string? Unit { get; set; }

        public int Stock { get; set; } = 0;

        public bool IsAvailable { get; set; } = true;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
