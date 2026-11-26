using UnityEngine;

/// <summary>
/// Each race has a specific participant type that defines how teams and racers participate.
/// </summary>
public enum ParticipantType
{
    /// <summary>
    /// Racers participate individually. Team affiliations are not considered.
    /// </summary>
    IndividualRacers,

    /// <summary>
    /// Each team may register x racers, that will compete in the race for that team.
    /// This number is usually 1 or 2.
    /// </summary>
    XPerTeam,

    /// <summary>
    /// Each team competes with one racer, but the racer may be switched out any rest stop during a race.
    /// </summary>
    Relay,
}
