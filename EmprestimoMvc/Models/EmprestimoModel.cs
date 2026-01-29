namespace EmprestimoMvc.Models;

public class EmprestimoModel
{
    public int Id { get; set; }

    public string Recebedor { get; set; } = string.Empty;

    public string Fornecedor { get; set; } = string.Empty;

    public string LivroEmprestado { get; set; } = string.Empty;

    public DateTime DataEmprestimo { get; set; }
}
