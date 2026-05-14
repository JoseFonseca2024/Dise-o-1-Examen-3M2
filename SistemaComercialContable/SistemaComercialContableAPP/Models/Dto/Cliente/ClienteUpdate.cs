using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Cliente
{
    public class ClienteUpdateDto
    {
        public string CodigoCliente { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public string? Telefono { get; set; }
    }
}
