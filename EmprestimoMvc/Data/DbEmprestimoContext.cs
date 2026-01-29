using EmprestimoMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace EmprestimoMvc.Data;

public class DbEmprestimoContext : DbContext
{
    public DbEmprestimoContext(DbContextOptions<DbEmprestimoContext> options) : base(options)
    {

    }

    public DbSet<EmprestimoModel> Emprestimos { get; set; }

    public DbSet<UsuarioModel> Usuarios { get; set; }
}
