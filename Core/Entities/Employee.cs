using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = default!;
    }
}
