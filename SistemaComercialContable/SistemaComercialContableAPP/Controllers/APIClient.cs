using SistemaComercialContableAPP.Models.Repository;
using SistemaComercialContableAPP.Models.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SistemaComercialContableAPP.Controllers
{
    public class APIClient
    {
        public HttpClient HttpClientInstance { get; }
        public IAuthRepository Autenticacion { get; }
        public IPerfilRepository Perfil { get; }
        public IEmpresaRepository Empresa  { get; }
        public ISucursalRepository Sucursales { get; }
        public ICategoriaRepository Categoria { get; }
        public IProductoRepository Producto { get; }
        public ICatalogoRepository Cuentas { get; }
        public IUsuarioRepository Usuario { get; }
        public IRolRepository Rol { get; }
        public ICajaRepository Caja { get; }
        public IClienteRepository Cliente { get;}
        public IAsientoContableRepository Asiento {  get; }
        public ILibrosContablesRepository Libro {  get; }
        public APIClient()
        {
            string apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"]!;
            HttpClientInstance = new HttpClient
            {
                BaseAddress = new Uri(apiBaseUrl)
            };

            Autenticacion = new AuthRepository(HttpClientInstance);
            Perfil = new PerfilRepository(HttpClientInstance);
            Empresa = new EmpresaRepository(HttpClientInstance);
            Sucursales = new SucursalRepository(HttpClientInstance);
            Categoria = new CategoriaRepository(HttpClientInstance);
            Producto = new ProductoRepository(HttpClientInstance);
            Cuentas = new CatalogoRepository(HttpClientInstance);
            Usuario = new UsuarioRepository(HttpClientInstance);
            Rol = new RolRepository(HttpClientInstance);
            Caja = new CajaRepository(HttpClientInstance);
            Cliente = new ClienteRepository(HttpClientInstance);
            Asiento = new AsientoContableRepository(HttpClientInstance);
            Libro = new LibrosContablesRepository(HttpClientInstance);
        }

        public void SetAuthToken(string token)
        {
            HttpClientInstance.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }
}
