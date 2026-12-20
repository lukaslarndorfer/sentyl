using NetCord;

namespace Sentyl.Discord.Commands;

public static class ManageGuildCheck
{
    // the permission check of a slash command does not apply to its component handlers, so each handler has to check again
    public static bool HasManageGuild(Interaction interaction) =>
        interaction.User is GuildInteractionUser { Permissions: var permissions }
        && permissions.HasFlag(Permissions.ManageGuild);
}
