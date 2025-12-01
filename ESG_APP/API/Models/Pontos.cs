public class Pontos
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; }

    public int TotalPontos { get; set; }
}