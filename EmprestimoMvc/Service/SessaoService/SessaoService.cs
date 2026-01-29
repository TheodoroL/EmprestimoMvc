using EmprestimoMvc.Models;
using Newtonsoft.Json;

namespace EmprestimoMvc.Service.SessaoService;

public class SessaoService : ISessaoInterface
{
    private readonly IHttpContextAccessor _acessor;
    private const string SessaoUsuarioKey = "sessaoUsuarioLogado";

    public SessaoService(IHttpContextAccessor acessor)
    {
        _acessor = acessor;
    }

    public UsuarioModel? BuscarSessao()
    {
        var context = _acessor.HttpContext;
        if (context == null) return null;

        string usuarioString = context.Session.GetString(SessaoUsuarioKey)!;
        Console.WriteLine(usuarioString);
        if (string.IsNullOrEmpty(usuarioString)) return null;

        return JsonConvert.DeserializeObject<UsuarioModel>(usuarioString);
    }

    public void CriarSessao(UsuarioModel usuario)
    {
        var context = _acessor.HttpContext;
        if (context == null) return;

        string usuarioJson = JsonConvert.SerializeObject(usuario);
        context.Session.SetString(SessaoUsuarioKey, usuarioJson);
    }

    public void RemoverSessao()
    {
        var context = _acessor.HttpContext;
        if (context == null) return;

        context.Session.Remove(SessaoUsuarioKey);
    }
}
