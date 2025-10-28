using Microsoft.AspNetCore.Mvc;
using OneToOneAPI_Demo.Data;
using OneToOneAPI_Demo.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class PeopleController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public PeopleController(ApplicationDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> CreatePersonWithPassport([FromBody] Person person)
    {
        if (person == null) return BadRequest();

        _db.Persons.Add(person);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = person.PersonId }, person);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var person = await _db.Persons.Include(p => p.Passport)
                      .FirstOrDefaultAsync(p => p.PersonId == id);
        if (person == null) return NotFound();
        return Ok(person);
    }
}
