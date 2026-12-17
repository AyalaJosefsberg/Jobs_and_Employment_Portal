using DTO;
using Entities;
namespace DALAPI
{
    public interface IEmployerDAL
    {
        public IEnumerable<Employer>? GetAllEmployers();
        public Employer? GetEmployerById(int id);
        public bool AddEmployer(Employer employer);
        public bool UpdateEmployer(int id, Employer employer);
        public bool DeleteEmployer(int id);
    }
}
