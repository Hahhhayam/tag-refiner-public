using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record UploadResume(string ResumeText) : IRequest<Guid>;

internal sealed class UploadResumeValidator : AbstractValidator<UploadResume>
{
    public UploadResumeValidator()
    {
        RuleFor(x => x.ResumeText).NotEmpty();
    }
}

internal sealed class UploadResumeHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<UploadResume, Guid>
{
    public async Task<Guid> Handle(UploadResume req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var resume = new Resume(req.ResumeText);

        var previousAnalysis = await analyses.GetLatestAsync(user.Id, ct);

        var analysis = ResumeAnalysis.Queue(user.Id, resume);
        analyses.Add(analysis);

        user.UploadResume(resume, analysis.Id, previousAnalysis?.Id);
        await users.UpdateAsync(user, ct);

        await uow.SaveChangesAsync(ct);

        return analysis.Id;
    }
}
