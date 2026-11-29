using Microsoft.EntityFrameworkCore;

namespace Jobs_and_Employment_Portal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (DBContext context = new DBContext())
            {
                try
                {
                    bool created = context.Database.EnsureCreated();
                    Console.WriteLine(created ? "Database created!" : "Database already exists.");
                    //create:
                    Console.WriteLine("Employer name:");
                    string eName = Console.ReadLine();
                    Console.WriteLine("Company name:");
                    string cName = Console.ReadLine();
                    Console.WriteLine("Email:");
                    string email = Console.ReadLine();
                    Employer newEmployer = new Employer()
                    {
                        EmployerName = eName,
                        CompanyName = cName,
                        Email = email
                    };
                    context.Employers.Add(newEmployer);
                    context.SaveChanges();
                    Console.WriteLine($"Added employer with Id {newEmployer.EmployerId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            using (DBContext context1 = new DBContext())
            {
                try
                {
                    //read:
                    List<Employer> employers = context1.Employers.ToList();
                    Console.WriteLine($"There are {employers.Count} employers in the database");
                    foreach (var emp in employers)
                        Console.WriteLine($"Id: {emp.EmployerId}, name: {emp.EmployerName}, CompanyName: {emp.CompanyName}, email: {emp.Email} ");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            using (DBContext context2 = new DBContext())
            {
                try
                {
                    //update:
                    Console.WriteLine("Enter id for update:");
                    if (!int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("Invalid id");
                        return;
                    }
                    Console.WriteLine("Employer name:");
                    string eName = Console.ReadLine();
                    Console.WriteLine("Company name:");
                    string cName = Console.ReadLine();
                    Console.WriteLine("Email:");
                    string email = Console.ReadLine();
                    Employer sUpdated = new Employer() { EmployerId = id, EmployerName = eName, CompanyName = cName, Email = email };
                    context2.Employers.Attach(sUpdated);
                    context2.Entry(sUpdated).State = EntityState.Modified;
                    context2.SaveChanges();
                    Console.WriteLine($"Employer with ID{id} was updated successfully!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            using (DBContext context3 = new DBContext())
            {
                try
                {
                    //search:
                    Console.WriteLine("Please enter id for searching:");
                    int id = int.Parse(Console.ReadLine());
                    Employer employer = context3.Employers.Find(id);
                    if (employer != null)
                        Console.WriteLine($"The employer with the id {id} is {employer.EmployerName}, company name:{employer.CompanyName}, email: {employer.Email}");
                    else
                        Console.WriteLine($"The employer with the id :{id} not found");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
        }
    }
}
