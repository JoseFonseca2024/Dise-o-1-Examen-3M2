using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Categorias
    {
        public int CategoriaID { get; set; }

        public int EmpresaID { get; set; }

        [Required, StringLength(80)]
        public string NombreCategoria { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Descripcion { get; set; }

        public Empresas? Empresa {  get; set; }
    }
}
