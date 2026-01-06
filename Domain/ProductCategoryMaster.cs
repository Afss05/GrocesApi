using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductCategoryMaster
    {
        [Key]
        public int ProductCategoryID { get; set; }

        [Required]
        public string StoreKey { get; set; }

        [Required]
        public string ProductCategoryName { get; set; }

        public string? ProductCategoryType { get; set; }

        public string? CategoryImage { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
