using NetCord;
using NetCord.Rest;

namespace Sentyl.Discord.Commands;

public static class ChannelMenu
{
    public const string CustomId = "setup-channel";

    public static ChannelMenuProperties Create() =>
        new(CustomId)
        {
            ChannelTypes = [ChannelType.TextGuildChannel, ChannelType.AnnouncementGuildChannel]
        };
}
