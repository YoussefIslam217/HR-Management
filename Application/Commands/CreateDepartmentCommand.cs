using Application.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Commands
{
    public class CreateDepartmentCommand : IRequest<DepartmentResponse>
    {
        public string Name { get; set; } = null!;
    }
}
