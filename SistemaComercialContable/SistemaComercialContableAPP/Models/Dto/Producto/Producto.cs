using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Producto
{
    public class ProductoDto
    {
        public int ProductoID { get; set; }
        public int CategoriaID { get; set; }
        public int CuentaID { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public decimal CostoPromedio { get; set; }
        public decimal Precio { get; set; }
        public bool Estado { get; set; }
        public string? ImagenProducto { get; set; }
    }

    public class ProductoCreateDto
    {
        public int CategoriaID { get; set; }
        public int EmpresaID { get; set; }
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public decimal CostoPromedio { get; set; }
        public string? ImagenProducto { get; set; }
    }

    public class ProductoUpdateDto
    {
        public int CategoriaID { get; set; }

        public string CodigoProducto { get; set; } = string.Empty;

        public string NombreProducto { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public decimal CostoPromedio { get; set; }

        public string? ImagenProducto { get; set; }
    }
}
