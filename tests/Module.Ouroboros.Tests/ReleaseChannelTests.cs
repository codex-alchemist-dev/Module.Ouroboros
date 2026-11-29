using Cdax.Ouroboros;

namespace Cdax.Ouroboros.Tests;

public sealed class ReleaseChannelTests
{
    [Theory]
    [InlineData("stable", ReleaseChannel.Stable)]
    [InlineData("  Beta ", ReleaseChannel.Beta)]
    [InlineData("NIGHTLY", ReleaseChannel.Nightly)]
    [InlineData("lts", ReleaseChannel.Lts)]
    public void TryParse_accepts_the_four_decided_channels(string text, ReleaseChannel expected)
    {
        Assert.True(ReleaseChannels.TryParse(text, out var channel));
        Assert.Equal(expected, channel);
    }

    [Theory]
    [InlineData("alpha")]
    [InlineData("latest-commit")]
    [InlineData("")]
    [InlineData(null)]
    public void TryParse_rejects_unknown_channels(string? text)
    {
        Assert.False(ReleaseChannels.TryParse(text, out _));
    }

    [Fact]
    public void Setting_values_round_trip()
    {
        foreach (var channel in Enum.GetValues<ReleaseChannel>())
        {
            Assert.True(ReleaseChannels.TryParse(ReleaseChannels.ToSettingValue(channel), out var parsed));
            Assert.Equal(channel, parsed);
        }
    }

    [Fact]
    public void Default_channel_is_stable()
    {
        Assert.Equal(ReleaseChannel.Stable, ReleaseChannels.Default);
    }
}
