using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductDiscount
    {
        [Key]
        public int ProductId { get; set; }

        public int ProductBrandId { get; set; }

        public int DiscountTypeID { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public bool IsActive { get; set; }

        public short ValidDays { get; set; }

        public DateTime CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime Modifiedby { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
