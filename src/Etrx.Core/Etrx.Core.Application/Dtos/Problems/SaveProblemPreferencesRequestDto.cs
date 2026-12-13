using System.ComponentModel.DataAnnotations;
using Etrx.Core.Application.Constants;

namespace Etrx.Core.Application.Dtos.Problems;

public record SaveProblemPreferencesRequestDto([Required] Dictionary<string, string>? Filters,
    [Required, StringLength(RequestLimits.MaxHandleLength)] string ExpectedHandle);
