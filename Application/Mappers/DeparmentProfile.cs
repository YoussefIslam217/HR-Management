using Application.Commands;
using Application.Responses;
using AutoMapper;
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappers
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentResponse>();

            CreateMap<DepartmentResponse, Department>();

            CreateMap<CreateDepartmentCommand, Department>();
        }
    }
}
