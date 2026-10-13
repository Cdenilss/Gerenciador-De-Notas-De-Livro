using GerenciadorDeLivro.Core.Entities;

namespace GerenciadorDeLivro.Application.Models.ViewModel.AvaliacaoViewModels;

public class AvaliacaoDoUsuarioViewModel
{
    public AvaliacaoDoUsuarioViewModel(Guid id, Guid livroId, string tituloLivro, decimal nota, string? descricao, DateTime dataInicioLeitura, DateTime dataFimLeitura)
    {
        Id = id;
        LivroId = livroId;
        TituloLivro = tituloLivro;
        Nota = nota;
        Descricao = descricao;
        DataInicioLeitura = dataInicioLeitura;
        DataFimLeitura = dataFimLeitura;
    }

    public Guid Id { get; init; }
    public Guid LivroId { get; init; }
    public string TituloLivro { get; init; }
    public decimal Nota { get; init; }
    public string? Descricao { get; init; }
    public DateTime DataInicioLeitura { get; init; }
    public DateTime DataFimLeitura { get; init; }

    public static AvaliacaoDoUsuarioViewModel FromEntity(Avaliacao entity)
        => new(entity.Id, entity.IdLivro, entity.Livro.Titulo, entity.Nota, entity.Descricao, entity.DataInicioLeitura,
            entity.DataFimLeitura);
    
}