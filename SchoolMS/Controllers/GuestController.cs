using Microsoft.AspNetCore.Mvc;
using SchoolMS.Dtos;
using SchoolMS.Models;
using SchoolMS.Repos.Interfaces;

namespace SchoolMS.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GuestController : ControllerBase
    {
        readonly IUnitOfWork context;

        public GuestController(IUnitOfWork unitOfWork)
        {
            context = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest(GuestDto deptdto)
        {
            if (deptdto == null)
            {
                return BadRequest();
            }

            //staffs id
            var staffList = new List<Staff>();
            for (int i = 0; i < deptdto.StaffIds.Count; i++)
            {
                var staff = await context.staff.GetByIdAsync(deptdto.StaffIds[i]);
                staffList.Add(staff);
            }


            var newv = new Guest
            {
                Name = deptdto.Name,
                Email = deptdto.Email,
                Room = new Room
                {
                    Type = deptdto.Roomname 
                },
                staff = staffList
            };

            await context.guest.AddAsync(newv);
            await context.SaveAsync();
            return Ok(
            new
            {
                newv.Name,
                newv.Email,
                RoomType = newv.Room?.Type,
                staff = newv.staff.Select(s => new { s.id })
            });
        } 

        [HttpGet("getByid")]
        public async Task<IActionResult> GetById(int id)
        {
            var a = await context.guest.GetByIdAsync(id);
            if (a == null)
            {
                return BadRequest();
            }

            return Ok(a);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestDto deptdto)
        {
            var guest = await context.guest.GetByIdWithStaffAsync(id);

            if (guest == null)
                return NotFound();

            guest.Name = deptdto.Name;
            guest.Email = deptdto.Email;
            guest.Room.Type = deptdto.Roomname;


            foreach (int staffId in deptdto.StaffIds)
            {
                var staff = await context.staff.GetByIdAsync(staffId);
                guest.staff.Add(staff);
            }

            await context.SaveAsync();

            return Ok(new
            {
                guest.Name,
                guest.Email,
                RoomType = guest.Room.Type,
                staff = guest.staff.Select(s => new { s.id })
            });
        }

        [HttpGet("getByid")]
        public async Task<IActionResult> getidw(int id)
        {
            var a = await context.guest.GetByIdAsync(id);
            if (a == null)
            {
                return BadRequest();
            }

            return Ok(a);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var guests = await context.guest.GetAllWithStaffAsync();

            return Ok(guests.Select(g => new
            {
                g.id,
                g.Name,
                g.Email,
                g.RoomId,
                RoomType = g.Room?.Type,
                staff = g.staff.Select(s => new { s.id, s.Name })
            }));
        }
        [HttpDelete]

        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await context.guest.GetByIdAsync(id);
            if (guest == null)
            {
                return NotFound();
            }
            context.guest.Delete(guest);
            await context.SaveAsync();
            return NoContent();
        }

    }
}
