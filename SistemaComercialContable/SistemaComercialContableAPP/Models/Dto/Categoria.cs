namespace SistemaComercialContableAPP.Models.Dto
{
    public class CategoriaDto
    {
        public int CategoriaID { get; set; }
        public int EmpresaID { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }

    public class CategoriaCreateDto
    {
        public int EmpresaID { get; set; }
        public string NombreCategoria { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }

    public class CategoriaUpdateDto
    {
        public string NombreCategoria { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
