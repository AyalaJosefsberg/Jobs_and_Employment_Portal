using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class EmployerDTO
    {
        public int Id { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int NumberOfJobsAssociated { get; set; }
    }
}
