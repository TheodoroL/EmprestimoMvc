using EmprestimoMvc.Data;
using EmprestimoMvc.DTO;
using EmprestimoMvc.Models;
using EmprestimoMvc.Service.LoginService.LoginService;
using EmprestimoMvc.Service.SenhaService;
using Microsoft.EntityFrameworkCore;

public class LoginService : ILoginInterface
{
    private readonly DbEmprestimoContext _db;
    private readonly ISenhaInterface _senha;
    public LoginService(DbEmprestimoContext db, ISenhaInterface senha)
    {
        _db = db;
        _senha = senha;
    }

    public async Task<ResponseModel<UsuarioModel>> Login(UsuarioLoginDTO usuarioLogin)
    {

        ResponseModel<UsuarioModel> response = new();
        try
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == usuarioLogin.Email);
            if (usuario == null)
            {
                response.Mensagem = "Credenciais invalidas!";
                response.Status = false;

                return response;
            }

            if (!_senha.VerififcarSenha(usuarioLogin.Senha, usuario.SenhaHash, usuario.SenhaSalt))
            {
                response.Mensagem = "Credenciais invalidas!";
                response.Status = false;

                return response;
            }

            response.Mensagem = "Usuário Logado com Sucesso";
            response.Dados = usuario;

            return response;

        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
            return response;
        }
    }


    public async Task<ResponseModel<UsuarioModel>> RegistrarUsuario(UsuarioRegisterDTO usuario)
    {
        var responde = new ResponseModel<UsuarioModel>();
        try
        {
            if (VerificarEmail(usuario))
            {
                responde.Mensagem = "Usuario Cadastrado";
                responde.Status = false;

                return responde;
            }

            _senha.CriarSenhaHash(usuario.Senha, out byte[] senhaHash, out byte[] senhaAlt);

            var usarioNovo = new UsuarioModel
            {
                Nome = usuario.Nome,
                Email = usuario.Email,
                SenhaHash = senhaHash,
                SenhaSalt = senhaAlt
            };

            _db.Add(usarioNovo);
            await _db.SaveChangesAsync();

            responde.Mensagem = "Usuario criado com sucesso";

        }
        catch (Exception e)
        {
            responde.Mensagem = e.Message;
            responde.Status = false;
        }

        return responde;

    }

    private bool VerificarEmail(UsuarioRegisterDTO usuarioDto)
    {
        var usuario = _db.Usuarios.FirstOrDefault(u => u.Email == usuarioDto.Email);

        return usuario != null;
    }

}