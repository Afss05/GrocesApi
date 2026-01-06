using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProdcutBrandMaster
    {
        [Key]
        public int ProductBrandMasterID { get; set; }

        [Required]
        public string ProductBrandName { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime ModifiedDate { get; set; }
    }
}
