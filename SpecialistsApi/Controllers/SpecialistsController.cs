using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using SpecialistsApi.Data;
using SpecialistsApi.Models;

namespace SpecialistsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpecialistsController: ControllerBase
{
    private readonly AppDbContext _db;

  public SpecialistsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Specialist>>> GetAll([FromQuery] int? minLevel)
    {
        IQueryable<Specialist> query = _db.Specialists;

        if (minLevel.HasValue)
        {
            query = query.Where(s => s.Level >= minLevel.Value);
        }

        var result = await query.ToListAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Specialist>> GetById(int id)
    {
        var spec = await _db.Specialists.FindAsync(id);

        if (spec is null)
        {
            return NotFound();
        }

        return Ok(spec);
    }

    [HttpPost]
    public async Task<ActionResult<Specialist>> Create(Specialist specialist)
    {
        if (specialist.Level > 10 || specialist.Level < 0)
        {
            return BadRequest("Level должен быть от 0 до 10");
        }

        specialist.Id = 0;
        _db.Specialists.Add(specialist);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new {Id = specialist.Id}, specialist);
    }

    [HttpDelete]
    public async Task<ActionResult<Specialist>> Delete(int id)
    {
        var spec = await _db.Specialists.FindAsync(id);
        if (spec is null)
        {
            return NotFound();
        }

        _db.Specialists.Remove(spec);
        await _db.SaveChangesAsync();
        var result = await _db.Specialists.ToListAsync();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Specialist>> Update(int id, Specialist updated)
    {
        if (updated.Level > 10 || updated.Level < 0) { return BadRequest("Level должен быть от 0 до 10"); }

        var spec = await _db.Specialists.FirstOrDefaultAsync(s => s.Id == id);
        if (spec is null) { return NotFound(); }

        spec.Name = updated.Name;
        spec.Level = updated.Level;
        await _db.SaveChangesAsync();
        return Ok(spec);
    }
}
