using EmprestimoMvc.DTO;
using EmprestimoMvc.Models;

namespace EmprestimoMvc.Service.LoginService.LoginService;

public interface ILoginInterface
{
    Task<ResponseModel<UsuarioModel>> RegistrarUsuario(UsuarioRegisterDTO usuario);
    Task<ResponseModel<UsuarioModel>> Login(UsuarioLoginDTO usuarioLogin);

}
