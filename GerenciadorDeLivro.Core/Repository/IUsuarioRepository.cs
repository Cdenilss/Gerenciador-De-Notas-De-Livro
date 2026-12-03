using GerenciadorDeLivro.Core.Entities;

namespace GerenciadorDeLivro.Core.Repository;

public interface IUsuarioRepository
{

    Task<ResultadoPaginado<Usuario>> GetPagina(int pagina, CancellationToken cancellationToken);
    Task<Usuario?> GetDetailsById(Guid id);
    Task<Usuario?> GetById(Guid id);
    Task<Usuario?> GetByEmail(string email);
    Task<Usuario?> GetByEmailParaRecuperacao(string email);
    Task<Guid>Add(Usuario usuario);
    Task Update(Usuario usuario);
    Task<bool> Exist(Guid id);
    Task<bool> EmailExiste(string email);
    Task<bool> EmailEmUsoPorOutroUsuario(string email, Guid userId, CancellationToken cancellationToken);
    
}
