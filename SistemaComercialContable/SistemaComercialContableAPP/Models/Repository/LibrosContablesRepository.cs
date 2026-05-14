using SistemaComercialContableAPP.Models.Dto.LibrosContables;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class LibrosContablesRepository : ILibrosContablesRepository
    {
        private readonly HttpClient _http;

        public LibrosContablesRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<LibroDiarioDto>> ObtenerLibroDiario(DateTime? desde, DateTime? hasta)
        {
            try
            {
                string url = $"LibrosContables/diario?";

                if (desde.HasValue)
                    url += $"desde={desde:yyyy-MM-dd}&";

                if (hasta.HasValue)
                    url += $"hasta={hasta:yyyy-MM-dd}";

                return await _http.GetFromJsonAsync<List<LibroDiarioDto>>(url)
                       ?? new List<LibroDiarioDto>();
            }
            catch
            {
                return new List<LibroDiarioDto>();
            }
        }

        public async Task<List<LibroMayorDto>> ObtenerLibroMayor(DateTime? desde, DateTime? hasta)
        {
            try
            {
                string url = $"LibrosContables/mayor?";

                if (desde.HasValue)
                    url += $"desde={desde:yyyy-MM-dd}&";

                if (hasta.HasValue)
                    url += $"hasta={hasta:yyyy-MM-dd}";

                return await _http.GetFromJsonAsync<List<LibroMayorDto>>(url)
                       ?? new List<LibroMayorDto>();
            }
            catch
            {
                return new List<LibroMayorDto>();
            }
        }
    }
}
