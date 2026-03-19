using CudApi_Hugo_Nuñez.Data;
using CudApi_Hugo_Nuñez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CudApi_Hugo_Nuñez.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElementosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ElementosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Elementos.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _context.Elementos.FindAsync(id);
            if (e == null) return NotFound();
            return Ok(e);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Elemento e)
        {
            _context.Elementos.Add(e);
            await _context.SaveChangesAsync();
            return Ok(e);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Elemento e)
        {
            if (id != e.Id) return BadRequest();
            _context.Entry(e).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(e);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _context.Elementos.FindAsync(id);
            if (e == null) return NotFound();
            _context.Elementos.Remove(e);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
