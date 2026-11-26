using GerenciadorDeLivro.Application.Models.Results;
using GerenciadorDeLivro.Application.Services;
using GerenciadorDeLivro.Core.Repository;
using MediatR;
using Microsoft.Extensions.Caching.Memory;

namespace GerenciadorDeLivro.Application.Commands.UsuarioCommands;

public class ChangePasswordHandler: IRequestHandler<ChangePasswordCommand, ResultViewModel>
{
    private readonly IAuthServices _authServices;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMemoryCache _cache;

    public ChangePasswordHandler(IAuthServices authServices, IUnitOfWork unitOfWork, IMemoryCache cache)
    {
        _authServices = authServices;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ResultViewModel> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Usuario.GetByEmailParaRecuperacao(request.Email);
        if (user is null)
            return ResultViewModel.Error("Código inválido");

        var cacheKey = $"RecoveryCode:{user.Id}";
        if (!_cache.TryGetValue(cacheKey, out string? code) || code != request.Code)
            return ResultViewModel.Error("Código inválido");

        var hash = _authServices.ComputeHash(request.NewPassword);
        user.UpdatePassword(hash);
        await _unitOfWork.CompleteAsync(cancellationToken);
        _cache.Remove(cacheKey);
        return ResultViewModel.Success();
    }
}
