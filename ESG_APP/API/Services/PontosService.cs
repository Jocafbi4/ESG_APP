public class PontosService
{
    private readonly PontosRepository _repo;

    public PontosService(PontosRepository repo)
    {
        _repo = repo;
    }

    public async Task<int> ObterSaldoAsync(int usuarioId)
    {
        return await _repo.GetSaldoAsync(usuarioId);
    }

    public int ConverterParaMilhas(int pontos)
    {
        return pontos / 10; // Exemplo: 10 pontos = 1 milha
    }
}
public class ParceirosService
{
    private readonly ParceirosRepository _repo;

    public ParceirosService(ParceirosRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Parceiro>> ListarAsync()
    {
        return await _repo.GetAllAsync();
    }
}