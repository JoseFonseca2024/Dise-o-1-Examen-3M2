using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Empresa
{
    public class EmpresaUpdateDto
    {
        public string NombreEmpresa { get; set; } = string.Empty;

        public string RUC { get; set; } = string.Empty;

        public string? Direccion { get; set; }

        public string? Telefono { get; set; }
    }
}
