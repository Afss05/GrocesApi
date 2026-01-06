using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class DeliveryPersonDetails
    {
        [Key]
        public int DeliveryPersonId { get; set; }

        public string DeliveryPersonFirstName { get; set; }

        public string DeliveryPersonLastName { get; set; }

        public int DeliveryPersonContactNumber { get; set; }

        public string DeliveryPersonEmail { get; set; }

        public string? DeliveryPersonStreet { get; set; }

        public string? DeliveryPersonAddrline1 { get; set; }

        public string DeliveryPersonAddrLine2 { get; set; }

        public string? DeliveryPersonCity { get; set; }

        public string? DeliveryPersonState { get; set; }

        public int? DeliveryPersonPin { get; set; }

        public string IdentityTypeId { get; set; }

        public bool? IsActive { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModfiedDate { get; set; }

        public int? ModifiedBy { get; set; }

        public DateTime? DeliveryPersonEffectivefrom { get; set; }

        public DateTime? DeliveryPersonEffectiveTo { get; set; }
    }
}
