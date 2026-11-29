using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Jobs_and_Employment_Portal
{
    public class DBContext: DbContext
    {
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Employer> Employers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<JobApplication> Applications { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (Environment.MachineName=="tichnut")
                optionsBuilder.UseSqlServer("Data Source=Library;Initial Catalog=Jobs_and_Employment_Portal;User ID=tichnut;Password=4321;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            else
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Jobs_and_Employment_Portal;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
