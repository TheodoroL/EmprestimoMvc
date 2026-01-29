using EmprestimoMvc.Service.SessaoService;
using Microsoft.AspNetCore.Mvc;

namespace EmprestimoMvc.Controllers;

public class HomeController : Controller
{
    private readonly ISessaoInterface _sessao;
    public HomeController(ISessaoInterface sessao)
    {
        _sessao = sessao;
    }
    public IActionResult Index()
    {

        var usuario = _sessao.BuscarSessao();

        if (usuario == null)
        {
            return RedirectToAction("Index", "Login");
        }

        return View();
    }

}
