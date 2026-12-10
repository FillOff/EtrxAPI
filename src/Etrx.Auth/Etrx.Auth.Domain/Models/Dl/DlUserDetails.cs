namespace Etrx.Auth.Domain.Models.Dl;

public record DlUserDetails(
    string? FirstName,
    string? LastName,
    DlEducation? Education
);
