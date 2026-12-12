using System.ComponentModel.DataAnnotations;

namespace Etrx.Core.Application.Dtos.Settings;

public record PageFiltersDto([Required] Dictionary<string, string>? Filters);
