using SistemaComercialContable.DTO.Libros_Contables;

namespace SistemaComercialContable.Services.Interfaces
{
    public interface ILibrosContablesService
    {
        Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta);
        Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta);
    }
}