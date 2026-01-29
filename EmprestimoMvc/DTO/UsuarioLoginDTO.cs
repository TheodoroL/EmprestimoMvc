using System.ComponentModel.DataAnnotations;

namespace EmprestimoMvc.DTO;

public class UsuarioLoginDTO
{
    [Required(ErrorMessage = "Digite o Email!")]
    [EmailAddress(ErrorMessage = "Digite um Email Válido!")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Digite a Senha!")]

    [MinLength(length: 6, ErrorMessage = "O minimo da senha é 6")]
    public string Senha { get; set; } = string.Empty;
}
