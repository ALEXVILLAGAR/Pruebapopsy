namespace PruebaPopsy.DTOs.Tareas
{
    public class CrearTarea
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime FechaVencimiento { get; set; }

        public int UsuarioId { get; set; }  // Solo se manda el Id del usuario
    }
}
