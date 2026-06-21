using Application.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Queries
{
    public class GetAllEmpolyeesQuery : IRequest<IList<EmployeeResponse>>
    {
    }
}
