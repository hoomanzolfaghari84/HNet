using HNet.Auth.Data;
using HNet.Auth.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using HNet.Auth.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Needed for LINQ methods


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HNet.Auth.Controllers
{
    //[Authorize(Roles = "Admin")]
    [Route("api/auth/admin/[controller]")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _dbContext;

        public ApplicationUserController(UserManager<ApplicationUser> userManager, ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }

        // GET: api/<ApplicationUserController>
        [HttpGet]
        public async Task<ActionResult<PagedResult<UserDTO>>> Get([FromQuery] UserQueryParams? queryParams = null)
        {
            
            if(queryParams == null) queryParams = new UserQueryParams();

            if (queryParams.PageSize <= 0) queryParams.PageSize = 10;
            if (queryParams.PageNumber <= 0) queryParams.PageNumber = 1;

            IQueryable<ApplicationUser> usersQuery = _dbContext.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
            {
                var searchTermLower = queryParams.SearchTerm.Trim().ToLowerInvariant();
                usersQuery = usersQuery.Where(u =>
                    u.Email != null && u.Email.ToLowerInvariant().Contains(searchTermLower) ||
                    u.UserName != null && u.UserName.ToLowerInvariant().Contains(searchTermLower));
            }

            var totalItems = await usersQuery.CountAsync();

            var pagedUsers = await usersQuery
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize)
                .ToListAsync();

            var userDtos = new List<UserDTO>();
            foreach (var user in pagedUsers)
            {                
                userDtos.Add(await UserDTO.FromApplicationUserAsync(user, _userManager));
            }

            var totalPages = (int)Math.Ceiling((double)totalItems / queryParams.PageSize);


            // Return a structured result with paging info
            var pagedResult = new PagedResult<UserDTO>
            {
                Items = userDtos,
                TotalItems = totalItems,
                PageNumber = queryParams.PageNumber,
                PageSize = queryParams.PageSize,
                TotalPages = totalPages
            };

            return Ok(pagedResult);

        }

        // GET api/<ApplicationUserController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationUser>> Get(Guid id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            return user is null ? NotFound($"User with ID '{id}' not found.") : Ok(UserDTO.FromApplicationUserAsync(user, _userManager));
        }

        // POST api/<ApplicationUserController>
        [HttpPost]
        public async Task<ActionResult<UserDTO>> Post([FromBody] CreateUserCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var newUser = new ApplicationUser { Email = command.Email, UserName = command.Email }; // Using email as username for simplicity
            var result = await _userManager.CreateAsync(newUser, command.Password);

            if (result.Succeeded)
            {
                // Optionally assign a default role here, e.g., "Member"
                await _userManager.AddToRoleAsync(newUser, "Member"); // Make sure "Member" role exists or adjust

                // Return the created user as a DTO
                return CreatedAtAction(nameof(Get), new { id = newUser.Id }, await UserDTO.FromApplicationUserAsync(newUser, _userManager));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return BadRequest(ModelState);
        }

        // PUT api/<ApplicationUserController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ApplicationUserController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
