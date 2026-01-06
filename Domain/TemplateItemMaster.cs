using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class TemplateItemMaster
    {
        [Key]
        public int TemplateItemID { get; set; }

        [Required]
        public int TemplateID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public int ProductVariantID { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string VariantLabel { get; set; }

        public int Quantity { get; set; } = 1;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
