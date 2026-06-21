using Application.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands
{
    public class CreateEmployeeCommand : IRequest<EmployeeResponse>
    {
        public string Name { get; set; } = null!;
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }
}
