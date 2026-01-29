using EmprestimoMvc.DTO;
using EmprestimoMvc.Service.LoginService.LoginService;
using EmprestimoMvc.Service.SessaoService;
using Microsoft.AspNetCore.Mvc;

namespace EmprestimoMvc.Controllers;

public class LoginController : Controller
{
    private readonly ILoginInterface _login;
    private readonly ISessaoInterface _sessao;
    public LoginController(ILoginInterface login, ISessaoInterface sessao)
    {
        _login = login;
        _sessao = sessao;

    }

    public IActionResult Index()
    {
        var usuario = _sessao.BuscarSessao();

        if (usuario != null) return RedirectToAction("Index", "Home");

        return View();
    }

    public IActionResult Logout()
    {
        _sessao.RemoverSessao();
        return RedirectToAction("Index");
    }

    public IActionResult Registrar()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(UsuarioRegisterDTO usuarioDto)
    {
        if (!ModelState.IsValid)
        {
            return View(usuarioDto);
        }

        var usuario = await _login.RegistrarUsuario(usuarioDto);

        if (!usuario.Status)
        {
            TempData.Remove("MensagemSucesso");
            TempData["MensagemErro"] = usuario.Mensagem;
            return View(usuarioDto);
        }

        TempData.Remove("MensagemErro");
        TempData["MensagemSucesso"] = usuario.Mensagem;

        return RedirectToAction("Index", "Login");
    }

    [HttpPost]
    public async Task<IActionResult> Login(UsuarioLoginDTO usuarioLogin)
    {

        if (!ModelState.IsValid)
        {
            return View("Index", usuarioLogin);
        }

        var usuario = await _login.Login(usuarioLogin);

        if (!usuario.Status)
        {
            TempData.Remove("MensagemSucesso");
            TempData["MensagemErro"] = usuario.Mensagem;
            return RedirectToAction("Index");
        }

        _sessao.CriarSessao(usuario.Dados!);

        TempData.Remove("MensagemErro");
        TempData["MensagemSucesso"] = usuario.Mensagem;


        return RedirectToAction("Index", "Home");
    }
}
