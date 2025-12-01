public class Reciclagem
{
    public int Id { get; set; }
    public string Tipo { get; set; }
    public decimal PesoKg { get; set; }
    public DateTime DataRegistro { get; set; }
    public int PontosGerados { get; set; }

    // Relação com usuário
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }
}