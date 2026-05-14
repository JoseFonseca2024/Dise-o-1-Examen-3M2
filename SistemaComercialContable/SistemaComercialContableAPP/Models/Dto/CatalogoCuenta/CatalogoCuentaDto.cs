using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.CatalogoCuenta
{
    public class CatalogoCuentasDto
    {
        public int CuentaID { get; set; }
        public int EmpresaID { get; set; }
        public string CodigoCuenta { get; set; } = string.Empty;
        public string NombreCuenta { get; set; } = string.Empty;
        public int TipoCuentaID { get; set; }
        public int? CuentaPadreID { get; set; }
        public int NivelCuenta { get; set; }
        public bool PermiteMovimiento { get; set; }
        public bool Estado { get; set; }
    }
}
