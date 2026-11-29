namespace Cdax.Ouroboros;

/// <summary>
/// Answers whether an update may start at a given time. Any module can supply one, so updates can wait for quiet periods.
/// </summary>
public interface IMaintenanceWindow
{
    /// <summary>Returns <see langword="true"/> when an update may start at <paramref name="now"/>.</summary>
    /// <param name="now">The time to check.</param>
    bool IsOpen(DateTimeOffset now);
}

/// <summary>The default window. It is always open, so no update is held back unless a module says so.</summary>
public sealed class AlwaysOpenMaintenanceWindow : IMaintenanceWindow
{
    /// <summary>The shared instance.</summary>
    public static AlwaysOpenMaintenanceWindow Instance { get; } = new();

    /// <inheritdoc/>
    public bool IsOpen(DateTimeOffset now) => true;
}
