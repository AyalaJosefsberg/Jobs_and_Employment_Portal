using System;
using System.Collections.Generic;
using System.Text;

namespace Jobs_and_Employment_Portal
{
    public class JobApplication
    {
        public int JobApplicationId { get; set; }

        public int CandidateID { get; set; }
        public Candidate Candidate { get; set; }

        public int JobId { get; set; }
        public Job Job { get; set; }

        public DateOnly ApplicationDate { get; set; }
        public string Status { get; set; }   //  "בבדיקה", "התקבל", "נדחה"
    }
}
