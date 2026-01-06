using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class VendorMaster
    {
        [Key]
        public int VendorID { get; set; }

        // =========================
        // Required fields
        // =========================
        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string VendorBusinessName { get; set; } = string.Empty;

        [Required]
        public long BusinessOwnerContact { get; set; }

        // =========================
        // Optional fields
        // =========================
        public string? BusinessOwnerName { get; set; }

        public long VendorContactNumber { get; set; }
        public long PrimaryContactNumber { get; set; }

        public string? Addrline1 { get; set; }
        public string? AddrLine2 { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }

        // =========================
        // System fields
        // =========================
        public bool IsActive { get; set; } = true;

        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
