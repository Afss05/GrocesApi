using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class OtpVerificationMaster
    {
        [Key]
        public int OtpVerificationID { get; set; }

        [Required]
        public string Mobile { get; set; }

        [Required]
        public string Otp { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        public bool IsVerified { get; set; } = false;

        public int Attempts { get; set; } = 0;

        public DateTime? CreatedDate { get; set; }
    }
}
