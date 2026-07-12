namespace SIGEBI.Application.Dtos.Catalogo
{
    public class AutorDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Apellido { get; set; } = string.Empty;

        public string? CorreoElectronico { get; set; } = string.Empty;


        public string? Especialidad { get; set; } = string.Empty;
    }
}
