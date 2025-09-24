using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaPopsy.DTOs.Tareas;
using PruebaPopsy.Entities;
using PruebaPopsy.Services;

namespace PruebaPopsy.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TareasController : ControllerBase
        {
            private readonly ContextDB _context;

            public TareasController(ContextDB context, TareasService tareaService)
            {
                _context = context;
               // _tareaService = tareaService;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<Tarea>>> GetTareas()
            {
                return await _context.Tareas.Include(t => t.Usuario).ToListAsync();
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Tarea>> GetTarea(int id)
            {
                var tarea = await _context.Tareas
                                          .Include(t => t.Usuario)
                                          .FirstOrDefaultAsync(t => t.Id == id);

                if (tarea == null) return NotFound();
                return tarea;
            }

            [HttpPost]
            public async Task<IActionResult> Crear([FromBody] CrearTarea dto)
            {
                var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId);
                if (usuario == null)
                    return BadRequest("El usuario no existe");

            //Validación cantidad de tareas pendientes
            //if (!await TareasService.PuedeCrearTareaAsync(dto.UsuarioId))
            //    return BadRequest("El usuario ya tiene 5 tareas pendientes y no puede agregar más.");


            var tarea = new Tarea
                {
                    Titulo = dto.Titulo,
                    Descripcion = dto.Descripcion,
                    FechaCreacion = DateTime.Now,
                    FechaVencimiento = dto.FechaVencimiento,
                    Estado = EstadoTarea.Pendiente,
                    UsuarioId = dto.UsuarioId
                };

                _context.Tareas.Add(tarea);
                await _context.SaveChangesAsync();

                return Ok(tarea);
            }

        [HttpPut("{id}")]
            public async Task<IActionResult> PutTarea(int id, Tarea tarea)
            {
                if (id != tarea.Id) return BadRequest();

                _context.Entry(tarea).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteTarea(int id)
            {
                var tarea = await _context.Tareas.FindAsync(id);
                if (tarea == null) return NotFound();

                _context.Tareas.Remove(tarea);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }
