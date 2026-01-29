using Microsoft.AspNetCore.Mvc;

namespace EmprestimoMvc.Controllers;

public class TesteController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
