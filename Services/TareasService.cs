using Microsoft.EntityFrameworkCore;
using PruebaPopsy.Entities;

namespace PruebaPopsy.Services
{
    public class TareasService
    {
        private readonly ContextDB _context;

        public TareasService(ContextDB context)
        {
            _context = context;
        }

        /// <summary>
        /// Verifica si un usuario puede crear una nueva tarea.
        /// Regla: No más de 5 tareas pendientes.
        /// </summary>
        public async Task<bool> PuedeCrearTareaAsync(int usuarioId)
        {
            var pendientes = await _context.Tareas
                .CountAsync(t => t.UsuarioId == usuarioId && t.Estado == EstadoTarea.Pendiente);

            return pendientes < 5;
        }
    }
}
