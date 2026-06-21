using Application.Commands;
using Core.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Handlers.Commands
{
    public class DeleteEmployeeCommandHandler(IEmployeeRepository employeeRepositories) : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IEmployeeRepository _employeeRepositories = employeeRepositories;
        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            return await _employeeRepositories.DeleteEmployee(request.Id);
        }
    }
}
