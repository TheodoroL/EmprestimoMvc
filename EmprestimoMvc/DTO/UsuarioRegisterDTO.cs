using System.ComponentModel.DataAnnotations;

namespace EmprestimoMvc.DTO;

public class UsuarioRegisterDTO
{
    [Required(ErrorMessage = "Digite o Nome do Usuario")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite o Email do Usuário")]
    [EmailAddress(ErrorMessage = "Digite um Email Válido")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite a senha do usuário")]
    [MinLength(length: 6, ErrorMessage = "O mininmo da senha é 6")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite a senha do usuário")]
    [MinLength(length: 6, ErrorMessage = "O mininmo da senha é 6")]
    [Compare("Senha", ErrorMessage = "As senhas não são iguais")]
    public string ConfirmaSenha { get; set; } = string.Empty;
}
