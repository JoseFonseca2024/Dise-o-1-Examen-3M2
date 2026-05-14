using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Producto
{
    public class ActualizarStockConfigDto
    {
        public int StockMinimo { get; set; }

        public int? StockMaximo { get; set; }
    }
}
