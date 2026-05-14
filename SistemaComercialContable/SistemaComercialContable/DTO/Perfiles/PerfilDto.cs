namespace SistemaComercialContable.DTO.Perfiles
{
    public class PerfilDto
    {
        public int PerfilID { get; set; }

        public int UsuarioID { get; set; }

        public string PrimerNombre { get; set; } = string.Empty;

        public string SegundoNombre { get; set; } = string.Empty;

        public string PrimerApellido { get; set; } = string.Empty;

        public string SegundoApellido { get; set; } = string.Empty;

        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        public string? Direccion { get; set; }
    }
}
