using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Entities;
using DALAPI;

namespace DAL
{
    public class EmployerDAL:IEmployerDAL
    {
        public IEnumerable<Employer>? GetAllEmployers()
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Employers.Include(e => e.JobsAssociated).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public Employer? GetEmployerById(int id)
        {
            try
            {
                using DBContext ctx = new();
                return ctx.Employers.Include(e => e.JobsAssociated).FirstOrDefault(e => e.EmployerId == id);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public bool AddEmployer(Employer employer)
        {
            try
            {
                using DBContext ctx = new();
                ctx.Employers.Add(employer);
                ctx.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public bool UpdateEmployer(int id, Employer employer)
        {
            try
            {
                using DBContext ctx = new();
                var existingEmployer = ctx.Employers.Find(id);
                if (existingEmployer==null) return false;   
                ctx.Entry(existingEmployer).CurrentValues.SetValues(employer);
                ctx.SaveChanges();
                return true;         
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public bool DeleteEmployer(int id)
        {
            try
            {
                using DBContext ctx = new();
                var employer = ctx.Employers.Find(id);
                if (employer == null) return false;
                ctx.Employers.Remove(employer);
                ctx.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
