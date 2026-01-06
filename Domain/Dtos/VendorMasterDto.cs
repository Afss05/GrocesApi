using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos
{
    public class VendorMasterDto
    {
        public int VendorID { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string VendorBusinessName { get; set; } = string.Empty;

        public string? BusinessOwnerName { get; set; }

        [Required]
        public long BusinessOwnerContact { get; set; }

        public long VendorContactNumber { get; set; }

        public long PrimaryContactNumber { get; set; }

        public string? Addrline1 { get; set; }

        public string? AddrLine2 { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        public string? State { get; set; }

        public string? PinCode { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
