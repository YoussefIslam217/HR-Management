using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Responses
{
    public class DepartmentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<EmployeeResponse> Employees { get; set; } = new();
    }
}
