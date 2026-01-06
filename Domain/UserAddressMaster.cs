using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class UserAddressMaster
    {
        [Key]
        public int UserAddressID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Mobile { get; set; }

        [Required]
        public string HouseStreet { get; set; }

        [Required]
        public string Area { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Pincode { get; set; }

        public string? Landmark { get; set; }

        public bool IsDefault { get; set; } = false;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
