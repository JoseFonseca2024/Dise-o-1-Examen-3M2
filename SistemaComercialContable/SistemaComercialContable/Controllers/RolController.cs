using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaComercialContable.DAO.Interfaces;
using SistemaComercialContable.DTO;

namespace SistemaComercialContable.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
  //  [Authorize]
    public class RolController : ControllerBase
    {
        private readonly IRolDAO _rolDAO;

        public RolController(IRolDAO rolDAO)
        {
            _rolDAO = rolDAO;
        }

        [HttpGet]
        public async Task<ActionResult<List<RolesDto>>> ObtenerRoles()
        {
            var roles = await _rolDAO.ObtenerRolesAsync();
            return Ok(roles);
        }

    }
}
