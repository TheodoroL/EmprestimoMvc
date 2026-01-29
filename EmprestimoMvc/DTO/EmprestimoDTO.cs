using System.ComponentModel.DataAnnotations;

namespace EmprestimoMvc.DTO;

public class EmprestimoDTO
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Digite o nome do Recebedor")]
    public string Recebedor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite o nome do Fornecedor")]
    public string Fornecedor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Digite o nome do Livro")]
    public string LivroEmprestado { get; set; } = string.Empty;
}
