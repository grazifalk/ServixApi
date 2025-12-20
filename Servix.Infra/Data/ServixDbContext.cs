using Microsoft.EntityFrameworkCore;
using ServixApi.Domain.Entites;

namespace ServixApi.Data;

public partial class ServixDbContext : DbContext
{
    public ServixDbContext()
    {
    }

    public ServixDbContext(DbContextOptions<ServixDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<LogAlteracaoStatus> LogAlteracaoStatus { get; set; }

    public DbSet<Ordem> Ordens { get; set; }

    public DbSet<Produto> Produtos { get; set; }

    public DbSet<Servico> Servicos { get; set; }

    public DbSet<Tecnico> Tecnicos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=localhost;Database=Servix;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clientes__71ABD0A757C05484");

            entity.Property(e => e.Id).HasColumnName("ClienteID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LogAlteracaoStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LogAlter__5E5499A8D102C934");

            entity.ToTable("LogAlteracaoStatus");

            entity.Property(e => e.Id).HasColumnName("LogID");
            entity.Property(e => e.DataAlteracao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OrdemId).HasColumnName("OrdemID");
            entity.Property(e => e.StatusAntigo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusNovo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Ordem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ordens__C356421D01245FCC");

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_AtualizarStatusConclusao");
                    tb.HasTrigger("trg_LogStatusAlterado");
                });

            entity.Property(e => e.Id).HasColumnName("OrdemID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TecnicoId).HasColumnName("TecnicoID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Ordens)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Ordens__ClienteI__3D5E1FD2");

            entity.HasOne(d => d.Tecnico).WithMany(p => p.Ordens)
                .HasForeignKey(d => d.TecnicoId)
                .HasConstraintName("FK__Ordens__TecnicoI__3E52440B");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Produtos__9C8800C35C8CF079");

            entity.Property(e => e.Id).HasColumnName("ProdutoID");
            entity.Property(e => e.Descricao)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Servico>(entity =>
        {
            entity.ToTable("Servicos");

            entity.HasKey(e => e.Id).HasName("PK_Servicos");

            entity.Property(e => e.Id).HasColumnName("ServicoID");

            entity.Property(e => e.OrdemId).HasColumnName("OrdemID");
            entity.Property(e => e.ProdutoId).HasColumnName("ProdutoID");
            entity.Property(e => e.Descricao).HasColumnName("Descricao").HasMaxLength(255);

            entity.HasOne(e => e.Ordem)
                .WithMany(o => o.Servicos)
                .HasForeignKey(e => e.OrdemId)
                .HasConstraintName("FK_Servicos_Ordem");

            entity.HasOne(e => e.Produto)
                .WithMany(p => p.Servicos)
                .HasForeignKey(e => e.ProdutoId)
                .HasConstraintName("FK_Servicos_Produto");
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tecnicos__C866A07D54EAE4DD");

            entity.Property(e => e.Id).HasColumnName("TecnicoID");
            entity.Property(e => e.Especialidade)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
