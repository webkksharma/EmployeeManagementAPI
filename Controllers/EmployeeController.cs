
using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees =
                await _employeeService.GetAllEmployeesAsync();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee =
                await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
                return NotFound("Employee not found.");

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(
            EmployeeRequestDto request)
        {
            var employee =
                await _employeeService.CreateEmployeeAsync(request);

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.Id },
                employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, EmployeeRequestDto request)
        {
            var result =
                await _employeeService.UpdateEmployeeAsync(id, request);

            if (!result)
                return NotFound("Employee not found.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var result =
                await _employeeService.DeleteEmployeeAsync(id);

            if (!result)
                return NotFound("Employee not found.");

            return NoContent();
        }

        
    }
}
