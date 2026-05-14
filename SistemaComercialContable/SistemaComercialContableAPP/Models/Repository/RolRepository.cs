using SistemaComercialContableAPP.Models.Dto;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository
{
    public class RolRepository : IRolRepository
    {
        private readonly HttpClient _http;

        public RolRepository(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<RolesDto>> ObtenerRoles()
        {
            try
            {
                var roles = await _http.GetFromJsonAsync<List<RolesDto>>($"Rol");
                return roles ?? new List<RolesDto>();
            }
            catch { return new List<RolesDto>(); }
        }
    }
}
