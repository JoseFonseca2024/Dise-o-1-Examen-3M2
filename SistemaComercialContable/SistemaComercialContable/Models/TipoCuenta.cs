using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class TipoCuenta
    {
        public int TipoCuentaID { get; set; }

        [Required, StringLength(50)]
        public string NombreTipo { get; set; } = string.Empty;
    }
}
