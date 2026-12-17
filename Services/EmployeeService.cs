using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Department = e.Department,
                    Salary = e.Salary,
                    IsActive = e.IsActive
                })
                .ToListAsync();
        }

        public async Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return null;
            }
            return MapToDto(employee);
        }

        public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto request)
        {
            var employee = new Employee
            {
                Name = request.Name,
                Email = request.Email,
                Department = request.Department,
                Salary = request.Salary
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return MapToDto(employee);

        }

        public async Task<bool> UpdateEmployeeAsync(int id, EmployeeRequestDto request)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if(employee == null)
            {
                return false;
            }

            employee.Name = request.Name;
            employee.Email = request.Email;
            employee.Department = request.Department;
            employee.Salary = request.Salary;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if(employee == null)
            {
                return false;
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
        private static EmployeeResponseDto MapToDto(Employee employee)
        {
            return new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name,
                Email = employee.Email,
                Department = employee.Department,
                Salary = employee.Salary,
                IsActive = employee.IsActive
            };
        }
    }
}
