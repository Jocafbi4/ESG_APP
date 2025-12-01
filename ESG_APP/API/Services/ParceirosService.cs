public class UsuarioService
{
    private readonly UsuarioRepository _repo;

    public UsuarioService(UsuarioRepository repo)
    {
        _repo = repo;
    }

    public async Task<Usuario> ObterAsync(int id)
    {
        return await _repo.GetById(id);
    }
}