using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductMaster
    {
        [Key]
        public int ProductID { get; set; }

        [Required]
        public string StoreKey { get; set; }

        [Required]
        public int ProductCategoryID { get; set; }

        // public int? VendorID { get; set; }

        [Required]
        public string ProductName { get; set; }

        public string? Brand { get; set; }

        public string? ProductDescription { get; set; }

        public bool HasVariants { get; set; } = false;

        public decimal? StartingPrice { get; set; }

        public decimal? OriginalPrice { get; set; }

        public decimal? Rating { get; set; }

        public bool IsPopular { get; set; } = false;

        public string? ProductImage { get; set; }

        public bool IsActive { get; set; } = true;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
