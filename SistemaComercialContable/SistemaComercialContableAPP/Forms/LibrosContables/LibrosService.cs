using SistemaComercialContableAPP.Models.Dto.LibrosContables;
using SistemaComercialContableAPP.Models.Repository.Interfaces;

namespace SistemaComercialContableAPP.Forms.LibrosContables
{
    public class LibrosService
    {
        private readonly ILibrosContablesRepository _repo;

        public LibrosService(ILibrosContablesRepository repo)
        {
            _repo = repo;
        }

        public Task<List<LibroDiarioDto>> GetDiario(DateTime desde, DateTime hasta)
            => _repo.ObtenerLibroDiario(desde, hasta);

        public Task<List<LibroMayorDto>> GetMayor(DateTime desde, DateTime hasta)
            => _repo.ObtenerLibroMayor(desde, hasta);
    }
}