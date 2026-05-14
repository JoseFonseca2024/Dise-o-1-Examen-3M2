using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO.Libros_Contables;
using SistemaComercialContable.Services.Interfaces;

namespace SistemaComercialContable.Services
{
    public class LibrosContablesService : ILibrosContablesService
    {
        private readonly ILibrosContablesDAO _dao;

        public LibrosContablesService(ILibrosContablesDAO dao)
        {
            _dao = dao;
        }

        public Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta)
            => _dao.ObtenerLibroDiario(desde, hasta);

        public Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta)
            => _dao.ObtenerLibroMayor(desde, hasta);
    }
}
