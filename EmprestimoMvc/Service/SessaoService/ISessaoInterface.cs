using EmprestimoMvc.Models;

namespace EmprestimoMvc.Service.SessaoService;

public interface ISessaoInterface
{
    UsuarioModel? BuscarSessao();

    void CriarSessao(UsuarioModel usuario);
    void RemoverSessao();

}
