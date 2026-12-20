using NetCord;
using NetCord.Rest;

namespace Sentyl.Discord.Commands;

public static class EphemeralMessage
{
    public static InteractionCallbackProperties Create(string content) =>
        InteractionCallback.Message(new InteractionMessageProperties
        {
            Content = content,
            Flags = MessageFlags.Ephemeral
        });
}
