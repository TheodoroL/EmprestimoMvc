using System.Data;
using EmprestimoMvc.Data;
using EmprestimoMvc.DTO;
using EmprestimoMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmprestimoMvc.Service.EmprestimoService;

public class EmpresitmoService : IEmprestimoInterface
{
    private readonly DbEmprestimoContext _db;

    public EmpresitmoService(DbEmprestimoContext db)
    {
        _db = db;
    }

    public async Task<DataTable> BuscarDadosEmprestimoExcel()
    {
        var dt = new DataTable
        {
            TableName = "Dados de Emprestimos"
        };
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Recebedor", typeof(string));
        dt.Columns.Add("Fornecedor", typeof(string));
        dt.Columns.Add("Livro", typeof(string));
        dt.Columns.Add("Data Emprestimo", typeof(DateTime));

        var dados = await BuscarTodosEmprestimos();

        if (dados.Dados!.Count > 0)
        {
            foreach (var item in dados.Dados)
            {
                dt.Rows.Add(item.Id, item.Recebedor, item.Fornecedor, item.LivroEmprestado, item.DataEmprestimo);
            }
        }

        return dt;
    }

    public async Task<ResponseModel<EmprestimoModel>> BuscarTEmprestimosPorId(int? id)
    {
        var response = new ResponseModel<EmprestimoModel>();

        try
        {
            var emprestimos = await _db.Emprestimos.FirstOrDefaultAsync(emprestimo => emprestimo.Id == id);

            if (id == null)
            {
                response.Mensagem = "Emprestimo não localizado";
                response.Status = false;
                return response;
            }

            if (emprestimos == null)
            {
                response.Mensagem = "Emprestimo não localizado";
                response.Status = false;

                return response;
            }

            response.Dados = emprestimos;
            response.Mensagem = "Empréstimos buscados com sucesso.";
        }
        catch (Exception ex)
        {
            response.Status = false;
            response.Mensagem = $"Erro ao buscar empréstimos: {ex.Message}";
        }

        return response;
    }

    public async Task<ResponseModel<List<EmprestimoModel>>> BuscarTodosEmprestimos()
    {
        var response = new ResponseModel<List<EmprestimoModel>>();

        try
        {
            var emprestimos = await _db.Emprestimos.ToListAsync();
            response.Dados = emprestimos;
            response.Mensagem = "Empréstimos buscados com sucesso.";
        }
        catch (Exception ex)
        {
            response.Status = false;
            response.Mensagem = $"Erro ao buscar empréstimos: {ex.Message}";
        }

        return response;
    }

    public async Task<ResponseModel<EmprestimoModel>> CriarEmprestimo(EmprestimoDTO emprestimo)
    {
        var response = new ResponseModel<EmprestimoModel>();

        try
        {
            var novoEmprestimo = new EmprestimoModel
            {
                Recebedor = emprestimo.Recebedor,
                Fornecedor = emprestimo.Fornecedor,
                LivroEmprestado = emprestimo.LivroEmprestado,
                DataEmprestimo = DateTime.Now
            };

            await _db.AddAsync(novoEmprestimo);
            await _db.SaveChangesAsync();

            response.Dados = novoEmprestimo;
            response.Mensagem = "Emprestimo criado com sucesso!";

        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
        }
        return response;
    }

    public async Task<ResponseModel<EmprestimoModel>> DeletarEmprestimo(EmprestimoDTO emprestimo)
    {
        ResponseModel<EmprestimoModel> response = new();

        try
        {
            var buscarEmprestimo = await BuscarTEmprestimosPorId(emprestimo.Id);

            if (!buscarEmprestimo.Status)
            {
                response.Mensagem = "Empréstimo não encontrado!";
                response.Status = false;
                return response;
            }

            _db.Emprestimos.Remove(buscarEmprestimo.Dados!);
            await _db.SaveChangesAsync();

            response.Mensagem = "Empréstimo deletado com sucesso";
            response.Status = true;
        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
        }

        return response;
    }


    public async Task<ResponseModel<EmprestimoModel>> EditarEmprestimo(EmprestimoDTO emprestimo)
    {
        ResponseModel<EmprestimoModel> response = new();

        try
        {
            var emprestimoExistente = await BuscarTEmprestimosPorId(emprestimo.Id);
            if (emprestimo == null)
            {
                response.Mensagem = "Não foi possivel atualizar esse emprestimo!";
                response.Status = false;

                return response;
            }

            emprestimoExistente.Dados!.Recebedor = emprestimo.Recebedor;
            emprestimoExistente.Dados!.Fornecedor = emprestimo.Fornecedor;
            emprestimoExistente.Dados!.LivroEmprestado = emprestimo.LivroEmprestado;

            _db.Update(emprestimoExistente.Dados);
            await _db.SaveChangesAsync();

            response.Dados = emprestimoExistente.Dados;
            response.Mensagem = "Emprestimo atualizado com sucesso!";

        }
        catch (Exception ex)
        {
            response.Mensagem = ex.Message;
            response.Status = false;
        }

        return response;
    }
}
