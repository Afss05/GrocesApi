using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductFormMaster
    {
        [Key]
        public int ProductFormID { get; set; }

        [Required]
        public int ProductID { get; set; }

        [Required]
        public string ProductFormName { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
