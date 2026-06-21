using Application.Queries;
using Application.Responses;
using AutoMapper;
using Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Handlers.Queries
{
    public class GetAllEmpolyeesQueryHandler : IRequestHandler<GetAllEmpolyeesQuery, IList<EmployeeResponse>>
    {
        private readonly IEmployeeRepository _employeeRepositories;
        private readonly IMapper _mapper;
        public GetAllEmpolyeesQueryHandler(IEmployeeRepository employeeRepositories, IMapper mapper)
        {
              _employeeRepositories= employeeRepositories;
            _mapper= mapper;
        }
        public async Task<IList<EmployeeResponse>> Handle(GetAllEmpolyeesQuery request, CancellationToken cancellationToken)
        {
            var emps = await _employeeRepositories.GetAllAsync();

            var empsMap = _mapper.Map<List<EmployeeResponse>>(emps);

            return empsMap;
        }
    }
}
