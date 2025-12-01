public class ReciclagemService
{
    private readonly ReciclagemRepository _repo;
    private readonly UsuarioRepository _usuarioRepo;

    public ReciclagemService(ReciclagemRepository repo, UsuarioRepository usuarioRepo)
    {
        _repo = repo;
        _usuarioRepo = usuarioRepo;
    }

    public async Task<Reciclagem> RegistrarReciclagemAsync(string tipo, decimal pesoKg, int usuarioId)
    {
        // validações
        if (!_usuarioRepo.Exists(usuarioId))
            throw new Exception("Usuário não existe");

        if (pesoKg <= 0)
            throw new Exception("Peso inválido");

        // calcular pontos
        int pontos = CalcularPontos(tipo, pesoKg);

        var reciclagem = new Reciclagem
        {
            Tipo = tipo,
            PesoKg = pesoKg,
            DataRegistro = DateTime.Now,
            PontosGerados = pontos,
            UsuarioId = usuarioId
        };

        await repo.SaveAsync(reciclagem);
        return reciclagem;
    }

    public int CalcularPontos(string tipo, decimal pesoKg)
    {
        return tipo switch
        {
            "Plastico" => (int)(pesoKg * 10),
            "Papel" => (int)(pesoKg * 5),
            "Metal" => (int)(pesoKg * 15),
             => 0
        };
    }
}