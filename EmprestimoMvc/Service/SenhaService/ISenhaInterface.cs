namespace EmprestimoMvc.Service.SenhaService;

public interface ISenhaInterface
{
    public void CriarSenhaHash(string senha, out byte[] senhaHash, out byte[] senhaSalt);
    public bool VerififcarSenha(string senha, byte[] senhaHash, byte[] senhaSalt);
}
