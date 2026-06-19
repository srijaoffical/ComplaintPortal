using System;
using System.ComponentModel.DataAnnotations;

namespace TestApplication.Models
{
    public class Complaint
    {
        public int ComplaintId { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; }

        [Required]
        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        [Required]
        public ComplaintStatus Status { get; set; }

        [Display(Name = "Created Date")]
        [DataType(DataType.Date)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Raised By")]
        public int RaisedByUserId { get; set; }
    }
}
