using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Jobs_and_Employment_Portal
{
    public class Job
    {
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string JobDescriptionandRequirements { get; set; }
        public int EmployerId {  get; set; }
        public Employer Employer { get; set; }
        public string JobType { get; set; }
        public string JobStatus { get; set; }
        public DateOnly JobPostingDate { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public List<JobApplication> Applications { get; set; } = new();

    }
}
