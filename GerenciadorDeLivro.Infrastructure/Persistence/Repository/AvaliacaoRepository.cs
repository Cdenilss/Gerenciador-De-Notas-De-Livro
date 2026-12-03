using GerenciadorDeLivro.Core.Entities;
using GerenciadorDeLivro.Core.Repository;
using GerenciadorDeLivro.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeLivro.Infrastructure.Persistence.Repository;

public class AvaliacaoRepository:IAvaliacaoRepository
{
    private readonly GerenciadorDbContext _context;

    public AvaliacaoRepository(GerenciadorDbContext context)
    {
        _context = context;
    }

    public async Task<List<Avaliacao>> GetAll()
    {
        var avaliacao= await _context.Avaliacoes
            .Where(a=>!a.IsDeleted)
            .Include(a=>a.Livro).AsNoTracking()
            .ToListAsync();
        return avaliacao;
        
    }
    
    public async Task<Avaliacao?> GetById(Guid id)
    {
        return await _context.Avaliacoes.Where(a => !a.IsDeleted).SingleOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Avaliacao?> GetDetailsById(Guid id)
    {
        var avaliacao = await _context.Avaliacoes.Where(a => !a.IsDeleted)
            .Include(a => a.Livro)
            .Include(a => a.Usuario)
            .SingleOrDefaultAsync(a => a.Id == id);
        return avaliacao;
        
    }
    
    public Task<List<Avaliacao>> BuscarPorPeriodoDeConclusao(
        Guid usuarioId, DateTime inicio, DateTime fimExclusivo, CancellationToken cancellationToken)
    {
        return _context.Avaliacoes.AsNoTracking()
            .Where(a => !a.IsDeleted && a.IdUser == usuarioId
                && a.DataFimLeitura >= inicio && a.DataFimLeitura < fimExclusivo)
            .Include(a => a.Livro)
            .OrderBy(a => a.DataFimLeitura)
            .ThenBy(a => a.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAvaliacaoByUserId(Guid userId, Guid livroId)
    {
        return await _context.Avaliacoes
            .AnyAsync(a => a.IdUser == userId && a.IdLivro == livroId);
    }

}