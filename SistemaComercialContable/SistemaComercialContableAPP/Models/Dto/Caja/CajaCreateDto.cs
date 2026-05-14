using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Caja
{
    public class CajaCreateDto
    {
        public int SucursalID { get; set; }

        public string NombreCaja { get; set; } = string.Empty;
    }
}
