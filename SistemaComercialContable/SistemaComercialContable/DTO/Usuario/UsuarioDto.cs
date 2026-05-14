namespace SistemaComercialContable.DTO.Usuario
{
    public class UsuarioDto
    {
        public int UsuarioID { get; set; }

        public int EmpresaID { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;
        public int RolID { get; set; }

        public string Rol { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Estado { get; set; }
    }
}
