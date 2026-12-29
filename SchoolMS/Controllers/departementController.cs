using Microsoft.AspNetCore.Mvc;
using SchoolMS.Dtos;
using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class departementController : Controller
    {
        readonly IUnitOfWork context;

        public departementController(IUnitOfWork unitOfWork)
        {
            context = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> AddDept(Deptdto deptdto)
        {
            if(String.IsNullOrEmpty(deptdto.Name))
            {
                return BadRequest();
            }
            var newv = new Departement
            {
                Name = deptdto.Name,
                Email = deptdto.Email,
                Description = deptdto.Description,
            };

            await context.departement.AddAsync(newv);
            await context.SaveAsync();
            return Ok(newv);

        }


    }
}
