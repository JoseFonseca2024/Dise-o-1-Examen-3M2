using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Productos
    {
        public int ProductoID { get; set; }

        [Required]
        public int CategoriaID { get; set; }
        [Required]
        public int CuentaID { get; set; }

        [Required, StringLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string NombreProducto { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal CostoPromedio { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Estado { get; set; } = true;

        [StringLength(255)]
        public string? ImagenProducto { get; set; }

        public Categorias? Categoria { get; set; }
        public CatalogoCuentas? Cuenta {  get; set; }
    }
}
