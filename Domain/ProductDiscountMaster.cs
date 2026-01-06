using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductDiscountMaster
    {
        [Key]                          // 🔥 Primary Key
        public int DiscountTypeID { get; set; }

        public string? DiscountTypeName { get; set; }

        public short ValidityDays { get; set; }

        public string? OfferMessage { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
