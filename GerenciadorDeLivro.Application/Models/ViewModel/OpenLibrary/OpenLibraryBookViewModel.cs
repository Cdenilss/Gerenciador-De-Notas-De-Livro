using GerenciadorDeLivro.Core.Entities;

namespace GerenciadorDeLivro.Application.Models.ViewModel.OpenLibrary;

public class OpenLibraryBookViewModel
{
    
    public string? Titulo { get; set; }
        public List<string> Autores { get; set; } = [];
        public List<string>? Editoras { get; set; }= [];
        public int? AnoPrimeiraPublicacao { get; set; }
        public string? Isbn { get; set; }
        public string? UrlCapa { get; set; }


        // public static OpenLibraryBookViewModel FromEntity(Livro entity)
        // => new(entity.Titulo, entity.AnoDePublicacao, entity.ISBN, entity.CapaLivro)
        // {
        //     Autores = [entity.Autor],
        //     Editoras = [entity.Editora]
        // };
        //

}
