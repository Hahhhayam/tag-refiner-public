using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record DeleteAccount : IRequest<Unit>;

internal sealed class DeleteAccountHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<DeleteAccount, Unit>
{
    public async Task<Unit> Handle(DeleteAccount req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        await AnonymiseUserAnalysesAsync(ct);

        await users.DeleteAsync(user.Id, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }

    private async Task AnonymiseUserAnalysesAsync(CancellationToken ct)
    {
        var userAnalyses = await analyses.GetByUserAsync(currentUser.UserId, ct);
        foreach (var analysis in userAnalyses)
        {
            analysis.Anonymise();
            await analyses.UpdateAsync(analysis, ct);
        }
    }
}
