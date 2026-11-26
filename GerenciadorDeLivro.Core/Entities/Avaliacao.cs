namespace GerenciadorDeLivro.Core.Entities;

public class Avaliacao : BaseEntity
{
    protected Avaliacao() 
    {
        
    }

    public Avaliacao(decimal nota, string? descricao, Guid idUser, Guid idLivro, DateTime dataInicioLeitura, DateTime dataFimLeitura): base()
    {
        if (nota < 1 || nota > 5)
            throw new ArgumentOutOfRangeException(nameof(nota), "A nota deve estar entre 1 e 5.");
        if (dataFimLeitura.Date < dataInicioLeitura.Date)
            throw new ArgumentException("A data de fim não pode ser anterior à data de início.", nameof(dataFimLeitura));
        if (dataFimLeitura.Date > DateTime.Today)
            throw new ArgumentException("A data de fim não pode ser futura.", nameof(dataFimLeitura));

        Nota = nota;
        Descricao = descricao;
        IdUser = idUser;
        IdLivro = idLivro;
        DataInicioLeitura = dataInicioLeitura;
        DataFimLeitura = dataFimLeitura;
        
    }
    
    public decimal Nota { get; private set; }
    public string? Descricao { get; private set; }
    public Usuario Usuario { get; private set; }
    public Guid IdUser { get; private set; }
    public Livro Livro { get; private set; }
    public Guid IdLivro { get; private set; }
    public DateTime DataInicioLeitura { get; private set; }
    public DateTime DataFimLeitura { get; private set; }
    
}
