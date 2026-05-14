using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Empresa
{
    public class EmpresaDto
    {
        public int EmpresaID { get; set; }
        public string NombreEmpresa { get; set; } = string.Empty;
        public string RUC { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
