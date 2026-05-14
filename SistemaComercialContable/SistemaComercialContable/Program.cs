using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SistemaComercialContable;
using SistemaComercialContable.DAO;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.Data;
using SistemaComercialContable.DTO.Usuario;
using SistemaComercialContable.Services;
using SistemaComercialContable.Services.Interfaces;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero // Para que el token expire exactamente a la hora definida
    };
});

builder.Services.AddSingleton<ConexionDB>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuthDAO>();
builder.Services.AddScoped<EmpresaDAO>();
builder.Services.AddScoped<SucursalDAO>();
builder.Services.AddScoped<ProductoDAO>();
builder.Services.AddScoped<CategoriaDAO>();
builder.Services.AddScoped<CatalogoCuentasDAO>();
builder.Services.AddScoped<UsuarioDAO>();
builder.Services.AddScoped<RolDAO>();
builder.Services.AddScoped<CajaDAO>();
builder.Services.AddScoped<ClienteDAO>();
builder.Services.AddScoped<AsientoContableDAO>();
builder.Services.AddScoped<LibrosContablesDAO>();


builder.Services.AddScoped<IPerfilDAO, PerfilDAO>();
builder.Services.AddScoped<IPerfilService, PerfilService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IEmpresaDAO, EmpresaDAO>();
builder.Services.AddScoped<ISucursalDAO, SucursalDAO>();
builder.Services.AddScoped<ISucursalService, SucursalService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IProductoDAO, ProductoDAO>();
builder.Services.AddScoped<ICategoriaDAO, CategoriaDAO>();
builder.Services.AddScoped<ICatalogoCuentasDAO, CatalogoCuentasDAO>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IUsuarioDAO, UsuarioDAO>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IRolDAO, RolDAO>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<ICajaDAO, CajaDAO>();
builder.Services.AddScoped<ICajaService, CajaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IClientesDAO, ClienteDAO>();
builder.Services.AddScoped<IAsientoContableDAO, AsientoContableDAO>();
builder.Services.AddScoped<IAsientoContableService, AsientoContableService>();
builder.Services.AddScoped<ILibrosContablesService, LibrosContablesService>();
builder.Services.AddScoped<ILibrosContablesDAO, LibrosContablesDAO>();

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingConfig));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Sistema Comercial Contable", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Ingrese 'Bearer' [espacio] y luego su token.\r\n\r\nEjemplo: \"Bearer eyJhbGci...\""
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllers();

app.Run();
