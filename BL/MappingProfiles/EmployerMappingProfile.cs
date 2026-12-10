using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Entities;
using DTO;

namespace BL.MappingProfiles
{
    internal class EmployerMappingProfile : Profile
    {
        public EmployerMappingProfile()
        {
            CreateMap<EmployerDTO, Employer>()
                .ForMember(dest => dest.EmployerId, opt => opt.MapFrom(src => src.Id));

            CreateMap<Employer, EmployerDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.EmployerId))
                .ForMember(dest => dest.NumberOfJobsAssociated, opt => opt.MapFrom(src => src.JobsAssociated.Count));
        }
    }
}
