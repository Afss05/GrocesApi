using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class IdentityMaster
    {
        [Key]                          // 🔥 Primary Key must be NON-nullable
        public int IdentityTypeID { get; set; }

        public string? IdentityTypeName { get; set; }

        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
