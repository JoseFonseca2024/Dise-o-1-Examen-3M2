using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.CatalogoCuenta
{
    public class CatalogoCuentaUpdateDto
    {
        public int CuentaID { get; set; }
        public string NombreCuenta { get; set; } = string.Empty;

    }
}
