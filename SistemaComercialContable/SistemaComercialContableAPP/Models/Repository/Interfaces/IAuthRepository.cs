using SistemaComercialContableAPP.Models.Dto.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Models.Repository.Interfaces
{
    public interface IAuthRepository
    {
        Task<LoginResponse> LoginAsync(string user, string pass);
        Task<(bool Success, string Message)> RegistrarInicialAsync(RegistroInicialDto dto);
    }
}
