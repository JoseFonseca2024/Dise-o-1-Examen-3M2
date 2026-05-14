using AutoMapper;
using SistemaComercialContable.DTO;
using SistemaComercialContable.DTO.Caja;
using SistemaComercialContable.DTO.CatalogoCuentas;
using SistemaComercialContable.DTO.Inventario;
using SistemaComercialContable.DTO.Perfiles;
using SistemaComercialContable.DTO.Usuario;
using SistemaComercialContable.Models;

namespace SistemaComercialContable
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<EmpresaDto, Empresas>();
            CreateMap<EmpresaCreateDto, Empresas>();
            CreateMap<EmpresaUpdateDto, Empresas>();

            CreateMap<RolesDto, Roles>();

            CreateMap<UsuarioDto, Usuarios>();
            CreateMap<UsuarioCreateDto, Usuarios>();
            CreateMap<UsuarioUpdateDto, Usuarios>();

            CreateMap<PerfilDto, Perfiles>();
            CreateMap<PerfilCreateDto, Perfiles>();
            CreateMap<PerfilUpdateDto, Perfiles>();

            CreateMap<CajaDto, Cajas>();
            CreateMap<CajaCreateDto, Cajas>();
            CreateMap<CajaUpdateDto, Cajas>();

            CreateMap<Categorias, CategoriaDto>();
            CreateMap<CategoriaCreateDto, Categorias>();
            CreateMap<CategoriaUpdateDto, Categorias>();

            CreateMap<Productos, ProductoDto>();
            CreateMap<ProductoCreateDto, Productos>();
            CreateMap<ProductoUpdateDto, Productos>();

            CreateMap<CatalogoCuentas, CatalogoCuentasDto>();
            CreateMap<CatalogoCuentas, CatalogoCuentaCreateDto>();
            CreateMap<CatalogoCuentas, CatalogoCuentaUpdateDto>();

            CreateMap<Clientes, ClienteDto>();
            CreateMap<Clientes, ClienteUpdateDto>();
            CreateMap<Clientes, ClienteCreateDto>();
        }
    }
}
