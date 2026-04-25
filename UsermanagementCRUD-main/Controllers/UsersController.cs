using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
private readonly AppDbContext _context;

public UsersController(AppDbContext context)
{
_context=context;
}


// GET
[HttpGet]
public async Task<IActionResult> GetUsers()
{
return Ok(await _context.Users.ToListAsync());
}


// GET By Id
[HttpGet("{id}")]
public async Task<IActionResult> GetUser(int id)
{
var user=await _context.Users.FindAsync(id);

if(user==null)
return NotFound();

return Ok(user);
}


// POST
[HttpPost]
public async Task<IActionResult> CreateUser(User user)
{
if(!ModelState.IsValid)
return BadRequest(ModelState);

_context.Users.Add(user);

await _context.SaveChangesAsync();

return CreatedAtAction(
nameof(GetUser),
new {id=user.Id},
user
);
}


// PUT
[HttpPut("{id}")]
public async Task<IActionResult> UpdateUser(int id,User user)
{
if(id!=user.Id)
return BadRequest();

_context.Entry(user).State=EntityState.Modified;

await _context.SaveChangesAsync();

return NoContent();
}


// DELETE
[HttpDelete("{id}")]
public async Task<IActionResult> DeleteUser(int id)
{
var user=await _context.Users.FindAsync(id);

if(user==null)
return NotFound();

_context.Users.Remove(user);

await _context.SaveChangesAsync();

return NoContent();
}

}
}