using Etrx.Core.Application.Constants;
using Etrx.Core.Application.Dtos.Users;
using Etrx.Core.Application.Interfaces.Repositories;
using Etrx.Core.Application.Interfaces.Repositories.UnitOfWork;
using Etrx.Core.Application.Interfaces.Services;
using Etrx.Core.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Etrx.Core.Application.Services;

public sealed class StudentLinkService : IStudentLinkService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserSettingsRepository _settingsRepository;
    private readonly ILogger<StudentLinkService> _logger;

    public StudentLinkService(
        IUnitOfWork unitOfWork,
        IUserSettingsRepository settingsRepository,
        ILogger<StudentLinkService> logger)
    {
        _unitOfWork = unitOfWork;
        _settingsRepository = settingsRepository;
        _logger = logger;
    }

    public async Task<LinkDlStudentResponseDto> LinkDlStudentAsync(LinkDlStudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var students = await _unitOfWork.Users.GetStudentsForDlLinkAsync(cancellationToken);
        var student = students.FirstOrDefault(u => u.DlId == request.DlId)
            ?? await FindByNameAsync(students, request, cancellationToken);

        if (student is null || string.IsNullOrWhiteSpace(student.Handle))
        {
            return new LinkDlStudentResponseDto(null);
        }

        var currentHandle = await _settingsRepository.GetHandleAsync(request.UserId, Sources.Codeforces, cancellationToken);
        if (currentHandle is not null)
        {
            return new LinkDlStudentResponseDto(currentHandle);
        }

        await _settingsRepository.SaveAccountAsync(new UserAccount
        {
            UserId = request.UserId,
            Source = Sources.Codeforces,
            Handle = student.Handle,
            LinkedAt = DateTimeOffset.UtcNow
        }, resetProgress: false, cancellationToken);

        _logger.LogInformation("Linked Codeforces handle {Handle} to user {UserId} by DL id {DlId}.",
            student.Handle, request.UserId, request.DlId);

        return new LinkDlStudentResponseDto(student.Handle);
    }

    private async Task<User?> FindByNameAsync(List<User> students, LinkDlStudentRequestDto request,
        CancellationToken cancellationToken)
    {
        var firstName = NormalizeName(request.FirstName);
        var lastName = NormalizeName(request.LastName);
        if (firstName.Length == 0 || lastName.Length == 0)
        {
            return null;
        }

        var matches = students
            .Where(u => NormalizeName(u.FirstName) == firstName && NormalizeName(u.LastName) == lastName)
            .ToList();

        var free = matches.Where(u => u.DlId is null).ToList();
        if (free.Count != 1)
        {
            if (matches.Count > 1)
            {
                _logger.LogWarning("Several students named {LastName} {FirstName}; DL id {DlId} was not linked.",
                    request.LastName, request.FirstName, request.DlId);
            }

            return null;
        }

        var student = free[0];
        if (!await _unitOfWork.Users.SetDlIdAsync(student.Id, request.DlId, cancellationToken))
        {
            return null;
        }

        student.DlId = request.DlId;
        return student;
    }

    private static string NormalizeName(string? value) =>
        string.Join(' ', (value ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToLowerInvariant()
            .Replace('ё', 'е');
}
