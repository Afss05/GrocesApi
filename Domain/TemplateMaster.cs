using System;
using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class TemplateMaster
    {
        [Key]
        public int TemplateID { get; set; }

        [Required]
        public int UserID { get; set; }

        [Required]
        public string TemplateName { get; set; }

        public bool IsScheduled { get; set; } = false;

        public string? CreatedBy { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}
