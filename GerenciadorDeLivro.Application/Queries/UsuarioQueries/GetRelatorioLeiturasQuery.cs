using GerenciadorDeLivro.Application.Models.Results;
using MediatR;

namespace GerenciadorDeLivro.Application.Queries.UsuarioQueries;

public sealed record GetRelatorioLeiturasQuery(Guid UsuarioId, int Ano)
    : IRequest<ResultViewModel<byte[]>>;
