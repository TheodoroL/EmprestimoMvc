namespace EmprestimoMvc.Models;

public class UsuarioModel
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public byte[] SenhaHash { get; set; } = Array.Empty<byte>();
    public byte[] SenhaSalt { get; set; } = Array.Empty<byte>();
}
