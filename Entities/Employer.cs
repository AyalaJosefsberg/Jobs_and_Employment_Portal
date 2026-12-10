using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml.Linq;

namespace Entities
{
    public class Employer
    {
        [Key]
        public int EmployerId { get; set; }
        [Required]
        public string EmployerName { get; set; }= string.Empty;
        [Required]
        public string CompanyName { get; set; }= string.Empty;
        [Required]
        public string Email { get; set; }= string.Empty;
        public List<Job> JobsAssociated { get; set; } = new();
    }
}
