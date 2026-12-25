using FftStoryRecruits.Core.Domain;
using FftStoryRecruits.Core.Ports;

namespace FftStoryRecruits.Application.UseCases;

public sealed class RecruitmentAvailabilityService
{
    private readonly IRecruitmentRosterReader _rosterReader;
    private readonly RecruitmentGate _gate;

    public RecruitmentAvailabilityService(
        IRecruitmentRosterReader rosterReader,
        RecruitmentGate gate)
    {
        ArgumentNullException.ThrowIfNull(rosterReader);
        ArgumentNullException.ThrowIfNull(gate);

        _rosterReader = rosterReader;
        _gate = gate;
    }

    public RecruitmentAvailability Check(StoryCharacter character)
        => _gate.Evaluate(character, _rosterReader.ReadMemberships());
}
