using ClosedXML.Excel;
using EmprestimoMvc.DTO;
using EmprestimoMvc.Service.EmprestimoService;
using EmprestimoMvc.Service.SessaoService;
using Microsoft.AspNetCore.Mvc;

namespace EmprestimoMvc.Controllers;
public class EmprestimoController : Controller
{
    private readonly ISessaoInterface _sessao;
    private readonly IEmprestimoInterface _emprestimo;

    public EmprestimoController(ISessaoInterface sessao, IEmprestimoInterface emprestimo)
    {
        _sessao = sessao;
        _emprestimo = emprestimo;

    }
    public async Task<IActionResult> Index()
    {
        var usuario = _sessao.BuscarSessao();

        if (usuario == null)
        {
            return RedirectToAction("Index", "Login");
        }

        var resultado = await _emprestimo.BuscarTodosEmprestimos();

        return View(resultado.Dados);
    }

    public IActionResult Cadastrar()
    {
        var usuario = _sessao.BuscarSessao();

        if (usuario == null)
        {
            return RedirectToAction("Index", "Login");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(EmprestimoDTO emprestimo)
    {
        var usuario = _sessao.BuscarSessao();

        if (usuario == null)
        {
            return RedirectToAction("Index", "Login");
        }

        if (ModelState.IsValid)
        {
            var emprestimoCriado = await _emprestimo.CriarEmprestimo(emprestimo);
            if (!emprestimoCriado.Status)
            {
                TempData["MensagemErro"] = emprestimoCriado.Mensagem;
                return View(emprestimo);

            }

            TempData["MensagemSucesso"] = emprestimoCriado.Mensagem;
            return RedirectToAction("Index");
        }
        return View(emprestimo);
    }

    public async Task<IActionResult> Editar(int? id)
    {
        var usuario = _sessao.BuscarSessao();

        if (usuario == null)
        {
            return RedirectToAction("Index", "Login");
        }

        var emprestimo = await _emprestimo.BuscarTEmprestimosPorId(id);
        var emprestimoDTO = new EmprestimoDTO
        {
            Fornecedor = emprestimo.Dados!.Fornecedor,
            Recebedor = emprestimo.Dados!.Recebedor,
            LivroEmprestado = emprestimo.Dados!.LivroEmprestado,
            Id = emprestimo.Dados.Id
        };

        return View(emprestimoDTO);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EmprestimoDTO emprestimoNovo)
    {
        if (!ModelState.IsValid)
        {
            return View(emprestimoNovo);
        }
        var atualizandoEmprestimo = await _emprestimo.EditarEmprestimo(emprestimoNovo);
        if (!atualizandoEmprestimo.Status)
        {
            TempData["MensagemErro"] = atualizandoEmprestimo.Mensagem;
            return View(emprestimoNovo);
        }

        TempData["MensagemSucesso"] = atualizandoEmprestimo.Mensagem;
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Deletar(int? id)
    {
        if (id == 0 || id == null)
        {
            return BadRequest();
        }
        var emprestimo = await _emprestimo.BuscarTEmprestimosPorId(id);

        if (emprestimo == null)
        {
            return NotFound();
        }

        return View(emprestimo.Dados);
    }

    [HttpPost]
    public async Task<IActionResult> DeletarEmprestimoEnviado(EmprestimoDTO emprestimoDeletado)
    {
        var response = await _emprestimo.DeletarEmprestimo(emprestimoDeletado);

        if (!response.Status)
        {
            TempData["MensagemErro"] = response.Mensagem;
            return RedirectToAction("Index");
        }

        TempData["MensagemSucesso"] = response.Mensagem;
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Exportar()
    {
        var dados = await _emprestimo.BuscarDadosEmprestimoExcel();

        using (XLWorkbook workbook = new())
        {
            workbook.AddWorksheet(dados, "Emprestimos");

            using (MemoryStream stream = new())
            {
                workbook.SaveAs(stream);
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Emprestimos.xlsx");
            }
        }
    }

}
