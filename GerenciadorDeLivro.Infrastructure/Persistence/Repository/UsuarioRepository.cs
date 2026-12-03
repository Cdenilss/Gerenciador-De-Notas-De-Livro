using GerenciadorDeLivro.Core.Entities;
using GerenciadorDeLivro.Core.Repository;
using GerenciadorDeLivro.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeLivro.Infrastructure.Persistence.Repository;

public class UsuarioRepository :IUsuarioRepository
{
    private readonly GerenciadorDbContext _context;
    public UsuarioRepository(GerenciadorDbContext context)
    {
        _context = context;
    }
    public async Task<ResultadoPaginado<Usuario>> GetPagina(int pagina, CancellationToken cancellationToken)
    {
        var consulta = _context.Usuarios.AsNoTracking().Where(u => !u.IsDeleted);
        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta.OrderBy(u => u.Id)
            .Skip((pagina - 1) * ResultadoPaginado<Usuario>.TamanhoPagina)
            .Take(ResultadoPaginado<Usuario>.TamanhoPagina)
            .Include(u => u.AvaliacoesUserList).ThenInclude(a => a.Livro).ToListAsync(cancellationToken);
        return new(itens, pagina, total);
    }

    public async Task<Usuario?> GetDetailsById(Guid id)
    {
        var usuario = await _context.Usuarios
            .Where(u => !u.IsDeleted).Include(u=>u.AvaliacoesUserList).ThenInclude(l=>l.Livro)
            .SingleOrDefaultAsync(u=>u.Id == id);
        return usuario;
    }
    public async Task<Usuario?> GetById(Guid id)
    {
        return await _context.Usuarios.Where(u => !u.IsDeleted).SingleOrDefaultAsync(u=>u.Id == id);
    }

    public async Task<Usuario?> GetByEmail(string email)
    {
        return await _context.Usuarios
            .SingleOrDefaultAsync(u => !u.IsDeleted && u.Email == email);
    }

    public async Task<Usuario?> GetByEmailParaRecuperacao(string email)
    {
        var emailNormalizado = email.Trim().ToUpperInvariant();
        var usuarios = await _context.Usuarios
            .Where(u => !u.IsDeleted && u.Email.ToUpper() == emailNormalizado)
            .Take(2).ToListAsync();
        return usuarios.Count == 1 ? usuarios[0] : null;
    }

    public async Task<Guid> Add(Usuario usuario)
    {
        await _context.Usuarios.AddAsync(usuario);
        return usuario.Id;
        
    }
    public async Task  Update(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        
    }

    public async Task<bool> Exist(Guid id)
    {
       var user= await _context.Usuarios.AnyAsync(u=>u.Id == id && !u.IsDeleted);
       return user;
    }

    public Task<bool> EmailEmUsoPorOutroUsuario(string email, Guid userId, CancellationToken cancellationToken)
        => _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != userId, cancellationToken);

    public async Task<bool> EmailExiste(string email)
    {
        return await  _context.Usuarios.AnyAsync(u => u.Email == email);
        
    }
}
