using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductQuantityMaster
    {
        [Key]
        public int ProductQuantityID { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string ProductQuantityUnit { get; set; }

        [Required]
        public string ProductQuantity { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
