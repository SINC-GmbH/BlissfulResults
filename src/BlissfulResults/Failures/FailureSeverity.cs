namespace BlissfulResults;

/// <summary>
///     How badly a <see cref="Failure" /> is meant to be taken.
/// </summary>
/// <remarks>
///     The values are ordered, so aggregating the severity of several failures is a
///     <c>Max</c> over this enum.
/// </remarks>
public enum FailureSeverity
{
    /// <summary>No severity was stated. Only produced by aggregating over zero failures.</summary>
    Unspecified = 0,

    /// <summary>Expected, benign, usually not worth a log entry above debug level.</summary>
    Low = 1,

    /// <summary>The default: a regular business or technical failure.</summary>
    Normal = 2,

    /// <summary>Worth alerting on.</summary>
    High = 3,

    /// <summary>The operation left the system in a state that needs attention.</summary>
    Critical = 4
}
