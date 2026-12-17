using EmployeeManagementAPI.DTOs;

namespace EmployeeManagementAPI.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync();
        Task<EmployeeResponseDto?> GetEmployeeByIdAsync(int id);

        Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto request);

        Task<bool> UpdateEmployeeAsync(int id, EmployeeRequestDto request);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}
