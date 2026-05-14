using SistemaComercialContableAPP.Models.Repository;
using System.ComponentModel;

namespace SistemaComercialContableAPP.Forms.AsientosContables
{
    public class AsientosContablesService
    {
        public bool ValidarDebeHaber(
            int cuentaId,
            decimal debe,
            decimal haber,
            out string mensaje)
        {
            mensaje = string.Empty;

            if (cuentaId <= 0)
            {
                mensaje =
                    "Seleccione una cuenta válida.";

                return false;
            }

            if (debe <= 0 && haber <= 0)
            {
                mensaje =
                    "Debe ingresar un valor en debe o haber.";

                return false;
            }

            if (debe > 0 && haber > 0)
            {
                mensaje =
                    "No puede ingresar debe y haber al mismo tiempo.";

                return false;
            }

            return true;
        }

        public bool ExisteDuplicado(
            BindingList<DetalleAsientoDto> lista,
            int cuentaId,
            DetalleAsientoDto? actual = null)
        {
            return lista.Any(x =>
                x.CuentaID == cuentaId
                &&
                x != actual);
        }

        public decimal CalcularDiferencia(
            BindingList<DetalleAsientoDto> lista)
        {
            decimal totalDebe =
                lista.Sum(x => x.Debe);

            decimal totalHaber =
                lista.Sum(x => x.Haber);

            return totalDebe - totalHaber;
        }

        public bool ValidarAsiento(
            BindingList<DetalleAsientoDto> lista,
            out string mensaje)
        {
            mensaje = string.Empty;

            if (lista.Count < 2)
            {
                mensaje =
                    "El asiento debe tener al menos dos movimientos.";

                return false;
            }

            decimal totalDebe =
                lista.Sum(x => x.Debe);

            decimal totalHaber =
                lista.Sum(x => x.Haber);

            if (totalDebe != totalHaber)
            {
                mensaje =
                    "El asiento no está balanceado.";

                return false;
            }

            if (totalDebe <= 0)
            {
                mensaje =
                    "El asiento no contiene montos válidos.";

                return false;
            }

            return true;
        }

        public AsientoContableCreateDto ConstruirAsiento(
            int empresaId,
            DateTime fecha,
            string? descripcion,
            BindingList<DetalleAsientoDto> lista)
        {
            return new AsientoContableCreateDto
            {
                EmpresaID = empresaId,

                FechaAsiento = fecha,

                Descripcion = descripcion,

                Detalles = lista
                    .Select(x =>
                        new DetalleAsientoCreateDto
                        {
                            CuentaID = x.CuentaID,
                            Debe = x.Debe,
                            Haber = x.Haber
                        })
                    .ToList()
            };
        }
    }
}