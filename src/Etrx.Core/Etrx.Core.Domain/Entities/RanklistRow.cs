namespace Etrx.Core.Domain.Entities;
public class RanklistRow : Entity
{
    public string Handle { get; set; } = string.Empty;
    public int? PartyId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public List<string> MemberHandles { get; set; } = [];
    public int ContestId { get; set; }
    public string ParticipantType { get; set; } = string.Empty;

    public List<ProblemResult> ProblemResults { get; set; } = [];

    public int Rank { get; set; }
    public double Points { get; set; }
    public int Penalty { get; set; }
    public int SuccessfulHackCount { get; set; }
    public int UnsuccessfulHackCount { get; set; }
    public long? LastSubmissionTimeSeconds { get; set; }
}