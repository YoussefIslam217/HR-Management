using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories
{
    public interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task<bool> DeleteEmployee(int Id);
        Task<bool> ExistsAsync(int id);
        Task<(IEnumerable<Employee> Items, int TotalCount)> GetEmployeesPagedAsync
            (
            string? search,
            string? sortBy,
            bool isDescending,
            int pageNumber,
            int pageSize
            );
    }
}
