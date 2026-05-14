using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Sucursal
{
    public class SucursalDto
    {
        public int SucursalID { get; set; }
        public int EmpresaID { get; set; }
        public string NombreSucursal { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }
}
