using UnityEngine;

/// <summary>
/// Each race has a particulas RouteType, that defines the kind of route the race has.
/// </summary>
public enum RouteType
{
    /// <summary>
    /// There is a fixed path from start to finish. All racers follow the same path.
    /// </summary>
    FixedPath,

    /// <summary>
    /// There is a fixed start and end point. Each racers can decide for themselves which path to take to the finish.
    /// </summary>
    PointToPoint,

    /// <summary>
    /// There is a fixed circular path in a defined direction starting and ending at the same point. A number of laps is set that each racer has to complete.
    /// </summary>
    Laps,

    /// <summary>
    /// There is fixed start and end point, and set of checkpoints. Racers have to collect all checkpoints in any order before and then go to the finish.
    /// </summary>
    Checkpoints,

}
