public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Reciclagem> Reciclagens { get; set; }
    public DbSet<Pontos> Pontos { get; set; }
    public DbSet<Parceiro> Parceiros { get; set; }
}