
namespace SistemaComercialContable.DTO.AsientosContbales
{
    public class DetalleAsientoCreateDto
    {
        public int CuentaID { get; set; }

        public decimal Debe { get; set; }

        public decimal Haber { get; set; }
    }
}