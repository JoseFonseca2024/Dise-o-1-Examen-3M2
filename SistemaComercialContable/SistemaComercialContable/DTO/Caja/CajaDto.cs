namespace SistemaComercialContable.DTO.Caja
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
