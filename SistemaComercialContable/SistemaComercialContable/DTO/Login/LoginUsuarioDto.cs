namespace SistemaComercialContable.DTO.Login
{
    public class LoginUsuarioDto
    {
        public int UsuarioID { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public int EmpresaID { get; set; }
        public bool Estado { get; set; }
    }
}
