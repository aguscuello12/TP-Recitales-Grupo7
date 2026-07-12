using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP.Recitales.Api.Data;
using TP.Recitales.Api.DTOs;
using TP.Recitales.Api.Models;

namespace TP.Recitales.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requiere estar autenticado (token válido) para cualquier acción de este controller
    public class RecitalesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RecitalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/recitales
        [HttpGet]
        [Authorize(Policy = "VerRecitales")]
        public async Task<ActionResult<IEnumerable<Recital>>> GetAll()
        {
            var recitales = await _context.Recitales.ToListAsync();
            return Ok(recitales);
        }

        // GET: api/recitales/5
        [HttpGet("{id}")]
        [Authorize(Policy = "VerRecitales")]
        public async Task<ActionResult<Recital>> GetById(int id)
        {
            var recital = await _context.Recitales.FindAsync(id);
            if (recital == null)
            {
                return NotFound();
            }
            return Ok(recital);
        }

        // POST: api/recitales
        [HttpPost]
        [Authorize(Policy = "CrearRecitales")]
        public async Task<ActionResult<Recital>> Create(RecitalDto dto)
        {
            var recital = new Recital
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Artista = dto.Artista,
                Fecha = dto.Fecha,
                Lugar = dto.Lugar,
                PrecioEntrada = dto.PrecioEntrada,
                CantidadDisponible = dto.CantidadDisponible
            };

            _context.Recitales.Add(recital);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = recital.Id }, recital);
        }

        // PUT: api/recitales/5
        [HttpPut("{id}")]
        [Authorize(Policy = "EditarRecitales")]
        public async Task<IActionResult> Update(int id, RecitalDto dto)
        {
            var recital = await _context.Recitales.FindAsync(id);
            if (recital == null)
            {
                return NotFound();
            }

            recital.Nombre = dto.Nombre;
            recital.Descripcion = dto.Descripcion;
            recital.Artista = dto.Artista;
            recital.Fecha = dto.Fecha;
            recital.Lugar = dto.Lugar;
            recital.PrecioEntrada = dto.PrecioEntrada;
            recital.CantidadDisponible = dto.CantidadDisponible;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/recitales/5
        [HttpDelete("{id}")]
        [Authorize(Policy = "BorrarRecitales")]
        public async Task<IActionResult> Delete(int id)
        {
            var recital = await _context.Recitales.FindAsync(id);
            if (recital == null)
            {
                return NotFound();
            }

            _context.Recitales.Remove(recital);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}