using Cdax.Ouroboros;

namespace Cdax.Ouroboros.Tests;

public sealed class ResiboContractTests
{
    [Fact]
    public void Default_maintenance_window_is_always_open()
    {
        var window = AlwaysOpenMaintenanceWindow.Instance;

        Assert.True(window.IsOpen(DateTimeOffset.UnixEpoch));
        Assert.True(window.IsOpen(DateTimeOffset.MaxValue));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(2, 2, true)]
    [InlineData(3, 2, false)]
    [InlineData(-1, 2, false)]
    public void Skew_policy_accepts_only_clients_within_the_limit(int releasesBehind, int maxBehind, bool expected)
    {
        var policy = new VersionSkewPolicy(maxBehind);

        Assert.Equal(expected, policy.Accepts(releasesBehind));
    }

    [Fact]
    public void Audit_record_keeps_old_and_new_versions()
    {
        var from = UpdateVersion.Parse("1.2.0");
        var to = UpdateVersion.Parse("1.3.0");
        var at = new DateTimeOffset(2026, 11, 29, 8, 0, 0, TimeSpan.Zero);

        var record = new UpdateAuditRecord("Module.Ouroboros", from, to, at);

        Assert.Equal("Module.Ouroboros", record.Component);
        Assert.Equal(from, record.From);
        Assert.Equal(to, record.To);
        Assert.Equal(at, record.At);
    }
}
