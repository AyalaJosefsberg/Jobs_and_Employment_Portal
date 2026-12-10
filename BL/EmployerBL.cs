using System;
using System.Collections.Generic;
using System.Text;
using DAL;
using Entities;
using DTO;
using AutoMapper;
using BL.MappingProfiles;

namespace BL
{
    public class EmployerBL
    {
        private static readonly IMapper mapper = new MapperConfiguration(cfg =>
        {
              cfg.AddProfile<EmployerMappingProfile>();
        }).CreateMapper();
        public IEnumerable<EmployerDTO>? GetAllEmployers()
        {
            var employersEntity =new DAL.EmployerDAL().GetAllEmployers();
            if(employersEntity == null)
                return null;
            return employersEntity.Select(e => mapper.Map<EmployerDTO>(e)).ToList();
        }
        public EmployerDTO GetEmployerById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid employer ID");
            var employerEntity = new DAL.EmployerDAL().GetEmployerById(id);
            return mapper.Map<EmployerDTO>(employerEntity);
        }
        public bool AddEmployer(EmployerDTO employerDTO) 
        { 
            return new DAL.EmployerDAL().AddEmployer(mapper.Map<Employer>(employerDTO));
        }
        public bool UpdateEmployer(int id, EmployerDTO employerDTO)
        {
            if(id <= 0)
                throw new ArgumentException("Invalid employer ID");
            var employerEntity = mapper.Map<Employer>(employerDTO);
            employerEntity.EmployerId = id;
            return new DAL.EmployerDAL().UpdateEmployer(id, employerEntity);
        }
        public bool DeleteEmployer(int id)
        {
            if(id <= 0)
                throw new ArgumentException("Invalid employer ID");
            return new DAL.EmployerDAL().DeleteEmployer(id);
        }
    }
}
