namespace Cdax.Ouroboros;

/// <summary>
/// The release channel an install follows (docs/design/49 section 6, DECIDED): stable, beta, nightly and LTS.
/// The naming conflict with the older LTSC, Alpha and Latest-Commit names is OPEN in doc 49 section 12, so this set
/// follows the decided names and adds no version-matching rule for them.
/// </summary>
public enum ReleaseChannel
{
    /// <summary>The production channel. The default.</summary>
    Stable,

    /// <summary>Pre-release builds for testers.</summary>
    Beta,

    /// <summary>Automated builds from the newest commit.</summary>
    Nightly,

    /// <summary>Long-term support builds.</summary>
    Lts,
}

/// <summary>Setting-value mapping for <see cref="ReleaseChannel"/>.</summary>
public static class ReleaseChannels
{
    /// <summary>The channel an install follows until the operator picks another (doc 49: the production default).</summary>
    public const ReleaseChannel Default = ReleaseChannel.Stable;

    /// <summary>The setting value: <c>stable</c>, <c>beta</c>, <c>nightly</c> or <c>lts</c>.</summary>
    public static string ToSettingValue(ReleaseChannel channel) => channel switch
    {
        ReleaseChannel.Stable => "stable",
        ReleaseChannel.Beta => "beta",
        ReleaseChannel.Nightly => "nightly",
        ReleaseChannel.Lts => "lts",
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unknown release channel."),
    };

    /// <summary>Parses a setting value, ignoring case and surrounding space. Unknown values (including <c>alpha</c>) fail.</summary>
    public static bool TryParse(string? value, out ReleaseChannel channel)
    {
        switch (value?.Trim().ToLowerInvariant())
        {
            case "stable":
                channel = ReleaseChannel.Stable;
                return true;
            case "beta":
                channel = ReleaseChannel.Beta;
                return true;
            case "nightly":
                channel = ReleaseChannel.Nightly;
                return true;
            case "lts":
                channel = ReleaseChannel.Lts;
                return true;
            default:
                channel = Default;
                return false;
        }
    }
}
