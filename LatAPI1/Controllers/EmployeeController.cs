using LatAPI1.DTO;
using LatAPI1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace LatAPI1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EsemkaCorporationContext _context;

        public EmployeeController(EsemkaCorporationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll(string? search, int page = 1, int limit = 5)
        {
            var query = _context.Employees.AsQueryable();
            if (search != null)
            {
                query = query.Where(f => f.Name.Contains(search));
            }

            var data = query.Skip((page - 1) * limit).Take(limit).Select(e => new EmployeeDTO
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                HireDate = e.HireDate,
                CreatedAt = e.CreatedAt,
                DeletedAt = e.DeletedAt
            }).ToList();

            if (data.Count == 0)
            {
                return NotFound(new { message = "Data Not Found" });
            }
            return Ok(data);
        }

        [HttpGet("{Id}")]
        public IActionResult GetById(int Id)
        {
            var query = _context.Employees.AsQueryable();

            var data = query.Where(f => f.Id == Id).Select(e => new EmployeeDTO
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                PhoneNumber = e.PhoneNumber,
                HireDate = e.HireDate,
                CreatedAt = e.CreatedAt,
                DeletedAt = e.DeletedAt
            }).FirstOrDefault();

            if (data == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            return Ok(data);
        }

        [HttpPost] 
        public IActionResult PostEmployee(EmployeePost employee)
        {
            Employee newEmployee = new Employee()
            {
                Name = employee.Name,
                Email = employee.Email,
                Password = employee.password,
                PhoneNumber = employee.PhoneNumber,
                HireDate = employee.HireDate,
                CreatedAt = DateTime.Now,
                DeletedAt = null
            };

            _context.Employees.Add(newEmployee);
            _context.SaveChanges();

            return Ok(new { message = "Data Created Succesfully" });
            
        }

        [HttpPut("{Id}")]
        public IActionResult PutEmployee(int Id, EmployeePost request)
        {
            var dataEdit = _context.Employees.FirstOrDefault(f => f.Id == Id);

            if (dataEdit == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            dataEdit.Name = request.Name;
            dataEdit.Email = request.Email;
            dataEdit.Password = request.password;
            dataEdit.PhoneNumber = request.PhoneNumber;
            dataEdit.HireDate = request.HireDate;

            _context.Employees.Update(dataEdit);
            _context.SaveChanges();

            return Ok(new { message = "Data Edited Succesfully" });
        }

        [HttpDelete("{Id}")]
        public IActionResult DeleteEmployee(int Id)
        {
            var data = _context.Employees.FirstOrDefault(f => f.Id == Id);

            if (data == null)
            {
                return NotFound(new { message = "Data Not Found" });
            }

            _context.Employees.Remove(data);
            _context.SaveChanges();

            return Ok(new { message = "Data Deleted Succesfully" });
        }
    }
}
