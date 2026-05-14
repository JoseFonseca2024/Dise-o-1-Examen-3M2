using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class TurnosOperativos
    {
        public int TurnoID { get; set; }

        [Required]
        public int CajaID { get; set; }

        [Required]
        public int UsuarioID { get; set; }

        public DateTime FechaApertura { get; set; } = DateTime.Now;

        public DateTime? FechaCierre { get; set; }

        [Range(0, double.MaxValue)]
        public decimal MontoInicial { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MontoFinal { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = "ABIERTO";

        [StringLength(150)]
        public string? Observacion { get; set; }

        public Cajas? Caja {  get; set; }
        public Usuarios? Usuario { get; set; }
    }
}
