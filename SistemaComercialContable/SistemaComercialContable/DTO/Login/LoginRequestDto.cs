using System.ComponentModel.DataAnnotations;

namespace SistemaComercialContable.DTO.Login
{
    public class LoginRequestDto
    {
        [Required]
        public string User { get; set; } = string.Empty;

        [Required]
        public string Pass { get; set; } = string.Empty;
    }
}
