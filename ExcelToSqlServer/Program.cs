using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;

var options = new DbContextOptionsBuilder<EntityContext>()
    .UseSqlServer("server=; database=; trusted_connection=true; trustservercertificate=true")
    .Options;

using var context = new EntityContext(options);

var service = new AlunoImportService(context);

await service.ImportarAsync("caminhodoarquivo");

public class AlunoImportService
{
    private readonly EntityContext _context;

    public AlunoImportService(EntityContext context)
    {
        _context = context;
    }

    public async Task ImportarAsync(string caminhoArquivo)
    {
        var alunos = new List<Aluno>();

        using var workbook = new XLWorkbook(caminhoArquivo);
        var worksheet = workbook.Worksheet(1);

        var linhas = worksheet.RangeUsed().RowsUsed().Skip(1); // pula cabeçalho

        foreach (var linha in linhas)
        {
            var aluno = new Aluno
            {
                Nome = linha.Cell(1).GetString(),
                DataNascimento = linha.Cell(2).GetDateTime(),
                Sexo = linha.Cell(3).GetString().FirstOrDefault(),

                DataCadastro = DateTime.UtcNow,
                LoginCadastro = "Vorceek"
            };

            alunos.Add(aluno);
        }

        _context.Alunos.AddRange(alunos);
        await _context.SaveChangesAsync();

        Console.WriteLine($"{alunos.Count} alunos importados com sucesso.");
    }
}


public class EntityContext : DbContext
{
    public EntityContext(DbContextOptions<EntityContext> options) : base(options)
    {
    }

    public DbSet<Aluno> Alunos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("Alunos", "dbo"); ; // se o nome for esse

            entity.Property(e => e.Id).HasColumnName("id_aluno");
            entity.Property(e => e.Nome).HasColumnName("nome");
            entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento");
            entity.Property(e => e.Sexo).HasColumnName("sexo");
            entity.Property(e => e.DataCadastro).HasColumnName("data_cadastro");
            entity.Property(e => e.LoginCadastro).HasColumnName("login_cadastro");
        });
    }
}


public class Aluno
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public DateTime DataNascimento { get; set; }
    public char Sexo { get; set; }

    public DateTime DataCadastro { get; set; }
    public string LoginCadastro { get; set; } = string.Empty;
}