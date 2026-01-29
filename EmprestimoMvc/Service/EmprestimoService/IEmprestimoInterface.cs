using System.Data;
using EmprestimoMvc.DTO;
using EmprestimoMvc.Models;

namespace EmprestimoMvc.Service.EmprestimoService;

public interface IEmprestimoInterface
{
    Task<ResponseModel<List<EmprestimoModel>>> BuscarTodosEmprestimos();
    Task<ResponseModel<EmprestimoModel>> BuscarTEmprestimosPorId(int? id);
    Task<DataTable> BuscarDadosEmprestimoExcel();

    Task<ResponseModel<EmprestimoModel>> CriarEmprestimo(EmprestimoDTO emprestimo);

    Task<ResponseModel<EmprestimoModel>> EditarEmprestimo(EmprestimoDTO emprestimo);
    Task<ResponseModel<EmprestimoModel>> DeletarEmprestimo(EmprestimoDTO emprestimo);


}
