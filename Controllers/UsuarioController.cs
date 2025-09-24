using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PruebaPopsy.Entities;
using PruebaPopsy.DTOs.Usuarios;

namespace PruebaPopsy.Controllers
{

    [ApiController]
    [Route("api/v1/[controller]")]
    public class UsuariosController : ControllerBase
        {
            private readonly ContextDB _context;

            public UsuariosController(ContextDB context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
            {
                return await _context.Usuarios.ToListAsync();
            }

            [HttpGet("{id}")]
            public async Task<ActionResult<Usuario>> GetUsuario(int id)
            {
                var usuario = await _context.Usuarios
                                            .Include(u => u.Tareas)
                                            .FirstOrDefaultAsync(u => u.Id == id);

                if (usuario == null) return NotFound();
                return usuario;
            }

            [HttpPost]
            public async Task<IActionResult> Crear([FromBody] CrearUsuarioDto dto)
            {
                var usuario = new Usuario
                {
                    Nombre = dto.Nombre,
                    Email = dto.Email
                };

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

            return Ok(usuario);
        }

        [HttpPut("{id}")]
            public async Task<IActionResult> PutUsuario(int id, Usuario usuario)
            {
                if (id != usuario.Id) return BadRequest();

                _context.Entry(usuario).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteUsuario(int id)
            {
                var usuario = await _context.Usuarios.FindAsync(id);
                if (usuario == null) return NotFound();

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }

