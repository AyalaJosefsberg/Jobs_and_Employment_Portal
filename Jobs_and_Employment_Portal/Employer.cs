using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Jobs_and_Employment_Portal
{
    public class Employer
    {
        public int EmployerId { get; set; }
        public string EmployerName { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public List<Job> JobsAssociated { get; set; } = new();
    }
}
