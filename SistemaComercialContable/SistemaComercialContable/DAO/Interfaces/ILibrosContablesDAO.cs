using SistemaComercialContable.DTO.Libros_Contables;

namespace SistemaComercialContable.DAO.Interfaces
{
    public interface ILibrosContablesDAO
    {
        Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta);
        Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta);
    }
}
