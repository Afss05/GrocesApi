using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class ProductsPrice
    {
        [Key]                         // 🔥 Primary Key
        public int ProductPriceID { get; set; }

        public int ProductID { get; set; }

        public int ProductBrandId { get; set; }

        public decimal ProductUnitPrice { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
