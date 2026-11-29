namespace Cdax.Ouroboros;

/// <summary>
/// How far behind the newest release a client may be and still be accepted. The count is supplied by the caller,
/// which knows the release feed. The limit itself is an operator setting, so it has no default here.
/// </summary>
/// <param name="MaxReleasesBehind">The largest number of releases a client may trail the newest by. Zero means it must be current.</param>
public readonly record struct VersionSkewPolicy(int MaxReleasesBehind)
{
    /// <summary>Returns <see langword="true"/> when a client <paramref name="releasesBehind"/> the newest release is accepted.</summary>
    /// <param name="releasesBehind">How many releases the client trails the newest one. Negative values are refused.</param>
    public bool Accepts(int releasesBehind) => releasesBehind >= 0 && releasesBehind <= MaxReleasesBehind;
}
