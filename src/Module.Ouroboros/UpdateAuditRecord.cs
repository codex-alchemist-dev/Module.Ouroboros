namespace Cdax.Ouroboros;

/// <summary>
/// The record an update leaves behind: which component moved, from which version to which, and when.
/// Hosts write it to their audit log; this library only defines the shape.
/// </summary>
/// <param name="Component">The component or module that was updated.</param>
/// <param name="From">The version before the update.</param>
/// <param name="To">The version after the update.</param>
/// <param name="At">When the update happened.</param>
public sealed record UpdateAuditRecord(string Component, UpdateVersion From, UpdateVersion To, DateTimeOffset At);
