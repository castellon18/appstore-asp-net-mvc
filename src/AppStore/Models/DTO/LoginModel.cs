using System.ComponentModel.DataAnnotations;

namespace AppStore.Models.DTO
{
    public class LoginModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo {0} es requerido")]
        public string UserName { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo {0} es requerido")]
        public string Password { get; set; } = string.Empty;
    }
}