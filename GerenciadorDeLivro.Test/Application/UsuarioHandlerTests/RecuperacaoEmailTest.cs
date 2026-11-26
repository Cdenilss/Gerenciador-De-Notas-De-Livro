using FluentAssertions;
using GerenciadorDeLivro.Core.Entities;
using GerenciadorDeLivro.Infrastructure.Persistence.Data;
using GerenciadorDeLivro.Infrastructure.Persistence.Repository;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeLivro.Test.Application.UsuarioHandlerTests;

public class RecuperacaoEmailTest
{
    [Fact]
    public async Task BuscaIgnoraEspacosEMaiusculas()
    {
        var options = new DbContextOptionsBuilder<GerenciadorDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new GerenciadorDbContext(options);
        var user = new Usuario("Ana", "Ana@Exemplo.com", "hash");
        db.Usuarios.Add(user);
        await db.SaveChangesAsync();
        var found = await new UsuarioRepository(db).GetByEmailParaRecuperacao("  ana@exemplo.COM  ");
        found!.Id.Should().Be(user.Id);
    }

    [Fact]
    public async Task NaoSelecionaContaQuandoEmailNormalizadoEAmbiguo()
    {
        var options = new DbContextOptionsBuilder<GerenciadorDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new GerenciadorDbContext(options);
        db.Usuarios.AddRange(new Usuario("Ana", "Ana@Exemplo.com", "hash"), new Usuario("Outra", "ana@exemplo.com", "hash"));
        await db.SaveChangesAsync();
        var found = await new UsuarioRepository(db).GetByEmailParaRecuperacao("ANA@EXEMPLO.COM");
        found.Should().BeNull();
    }
}
