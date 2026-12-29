using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SchoolMS.Dtos;
using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StaffController: ControllerBase
    {
        readonly IUnitOfWork context;

        public StaffController(IUnitOfWork unitOfWork)
        {
            context = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> Addstaff(staffDto deptdto)
        {
            if (deptdto == null)
            {
                return BadRequest();
            }
            var newv = new Staff
            {
                
                Name = deptdto.Name,
                Email = deptdto.Email,
                phone = deptdto.phone,
                DepartementId = deptdto.DepartementId   
            };

            await context.staff.AddAsync(newv);
            await context.SaveAsync();
            return Ok(newv);
        }

        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        { 
          var a = await context.staff.GetByIdAsync(id);
            if (a == null)
            {
                return BadRequest();
            }

            return Ok(a);
        }

    }
}
