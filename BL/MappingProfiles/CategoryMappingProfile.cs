using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Entities;
using DTO;

namespace BL.MappingProfiles
{
    internal class CategoryMappingProfile: Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<CategoryDTO, Category>()
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Name));

            CreateMap<Category, CategoryDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.CategoryName));

        }
        
    }
}
