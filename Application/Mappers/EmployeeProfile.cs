using Application.Commands;
using Application.Responses;
using AutoMapper;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappers
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<Employee, EmployeeResponse>().ForMember(
                dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.Department.Name)
                );

            CreateMap<EmployeeResponse, Employee>();

            CreateMap<CreateEmployeeCommand, Employee>();
        }
    }
}
