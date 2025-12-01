using Api.Data;
using Api.Models;
using Microsoft.EntityFrameworkCore;

public class ReciclagemRepository : IReciclagemRepository
{
    private readonly AppDbContext _context;

    public ReciclagemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Reciclagem> GetByIdAsync(int id)
    {
        return await _context.Reciclagens
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Reciclagem>> GetPagedAsync(int page, int pageSize)
    {
        return await _context.Reciclagens
            .OrderByDescending(r => r.DataRegistro)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task AddAsync(Reciclagem reciclagem)
    {
        await _context.Reciclagens.AddAsync(reciclagem);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}