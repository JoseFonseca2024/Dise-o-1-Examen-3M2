using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Dto.Cliente
{
    public class ClienteDto
    {
        public int ClienteID { get; set; }
        public int EmpresaID { get; set; }
        public int CuentaID { get; set; }
        public string CodigoCliente { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }
}
