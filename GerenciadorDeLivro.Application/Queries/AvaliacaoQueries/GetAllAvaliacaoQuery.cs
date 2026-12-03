using GerenciadorDeLivro.Application.Models.ViewModel.AvaliacaoViewModels;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
namespace GerenciadorDeLivro.Application.Queries.AvaliacaoQueries;
public record GetAllAvaliacaoQuery(int Pagina = 1) : IRequest<ResultadoPaginado<AvaliacoesViewModel>>;
