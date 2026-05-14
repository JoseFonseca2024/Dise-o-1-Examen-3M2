using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.Models
{
    public class Facturas
    {
        public int FacturaID { get; set; }

        [Required]
        public int SucursalID { get; set; }

        [Required]
        public int ClienteID { get; set; }

        [Required]
        public int TurnoID { get; set; }

        public DateTime FechaFactura { get; set; } = DateTime.Now;

        [Range(0, double.MaxValue)]
        public decimal TasaIVA { get; set; } = 15;

        [Required, StringLength(20)]
        public string Estado { get; set; } = "EMITIDA";

        [StringLength(150)]
        public string? Observacion { get; set; }

        public Sucursales? Sucursal {  get; set; }
        public Clientes? Cliente { get; set; }
        public TurnosOperativos? Turno {  get; set; }
    }
}
