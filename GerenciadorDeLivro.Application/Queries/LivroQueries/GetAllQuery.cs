using GerenciadorDeLivro.Application.Models.ViewModel;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.LivroQueries;
public record GetAllQuery(int Pagina = 1, string? Titulo = null) : IRequest<ResultadoPaginado<LivrosItemViewModel>>;
