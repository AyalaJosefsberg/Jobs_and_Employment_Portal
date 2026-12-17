using AutoMapper;
using BL.MappingProfiles;
using DALAPI;
using DTO;
using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class EmployerBL
    {
        public readonly IEmployerDAL _employerDAL;
        public EmployerBL(IEmployerDAL employerDAL)
        {
            _employerDAL = employerDAL;
        }
        private static readonly IMapper mapper = new MapperConfiguration(cfg =>
        {
              cfg.AddProfile<EmployerMappingProfile>();
        }).CreateMapper();
        public IEnumerable<EmployerDTO>? GetAllEmployers()
        {
            var employersEntity =_employerDAL.GetAllEmployers();
            if(employersEntity == null)
                return null;
            return employersEntity.Select(e => mapper.Map<EmployerDTO>(e)).ToList();
        }
        public EmployerDTO GetEmployerById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid employer ID");
            var employerEntity = _employerDAL.GetEmployerById(id);
            return mapper.Map<EmployerDTO>(employerEntity);
        }
        public bool AddEmployer(EmployerDTO employerDTO) 
        { 
            return _employerDAL.AddEmployer(mapper.Map<Employer>(employerDTO));
        }
        public bool UpdateEmployer(int id, EmployerDTO employerDTO)
        {
            if(id <= 0)
                throw new ArgumentException("Invalid employer ID");
            var employerEntity = mapper.Map<Employer>(employerDTO);
            employerEntity.EmployerId = id;
            return _employerDAL.UpdateEmployer(id, employerEntity);
        }
        public bool DeleteEmployer(int id)
        {
            if(id <= 0)
                throw new ArgumentException("Invalid employer ID");
            return _employerDAL.DeleteEmployer(id);
        }
    }
}
