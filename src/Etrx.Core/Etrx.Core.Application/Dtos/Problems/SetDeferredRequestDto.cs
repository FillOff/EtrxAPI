using System.ComponentModel.DataAnnotations;
using Etrx.Core.Application.Constants;

namespace Etrx.Core.Application.Dtos.Problems;

public sealed record SetDeferredRequestDto(bool Deferred, [Required, StringLength(RequestLimits.MaxHandleLength)] string ExpectedHandle);
