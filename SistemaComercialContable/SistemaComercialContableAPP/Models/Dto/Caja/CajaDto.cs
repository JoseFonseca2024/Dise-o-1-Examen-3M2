using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Caja
{
    public class CajaDto
    {
        public int CajaID { get; set; }
        public int SucursalID { get; set; }
        public int CuentaID { get; set; }
        public string NombreCaja { get; set; } = string.Empty;
        public decimal SaldoActual { get; set; }
        public bool Estado { get; set; }
    }
}
