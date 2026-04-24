using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AlumnosController : ControllerBase
{
    private readonly AppDbContext _context;

    public AlumnosController(AppDbContext context)
    {
        _context = context;
    }

    // GET
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Alumno>>> Get()
    {
        return await _context.Alumnos.ToListAsync();
    }

    // POST
    [HttpPost]
    public async Task<ActionResult<Alumno>> Post(Alumno alumno)
    {
        _context.Alumnos.Add(alumno);
        await _context.SaveChangesAsync();
        return Ok(alumno);
    }

    // PUT
    [HttpPut("{carnet}")]
    public async Task<IActionResult> Put(int carnet, Alumno alumno)
    {
        if (carnet != alumno.Carnet) return BadRequest();

        _context.Entry(alumno).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE
    [HttpDelete("{carnet}")]
    public async Task<IActionResult> Delete(int carnet)
    {
        var data = await _context.Alumnos.FindAsync(carnet);

        if (data == null) return NotFound();

        _context.Alumnos.Remove(data);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

