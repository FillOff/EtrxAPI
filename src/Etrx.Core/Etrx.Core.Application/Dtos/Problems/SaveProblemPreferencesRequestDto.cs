using System.ComponentModel.DataAnnotations;

namespace Etrx.Core.Application.Dtos.Problems;

public record SaveProblemPreferencesRequestDto([Required] Dictionary<string, string>? Filters,
    [Required] Guid? ExpectedUserId);
