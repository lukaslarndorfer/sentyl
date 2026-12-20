using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using Sentyl.Persistence;

namespace Sentyl.Discord.Commands;

public class ChannelModule(IGuildConfigStore configStore, ILogger<ChannelModule> logger) : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("channel", "Choose a channel where the untis messages go",
                  DefaultGuildPermissions = Permissions.ManageGuild,
                  Contexts = [InteractionContextType.Guild])]
    public async Task ChooseChannelAsync()
    {
        if (Context.Interaction.GuildId is not { } guildId)
        {
            await RespondAsync(EphemeralMessage.Create("/channel only works inside a server, not in direct messages."));
            return;
        }

        if (!ManageGuildCheck.HasManageGuild(Context.Interaction))
        {
            await RespondAsync(EphemeralMessage.Create("You need the **Manage Server** permission to change the channel."));
            return;
        }

        try
        {
            GuildConfig? config = await configStore.GetAsync(guildId, CancellationToken.None);
            if (config is null)
            {
                await RespondAsync(EphemeralMessage.Create("Run `/setup` first, then choose a channel."));
                return;
            }

            await RespondAsync(InteractionCallback.Message(new InteractionMessageProperties
            {
                Content = "Choose the channel for notifications:",
                Flags = MessageFlags.Ephemeral,
                Components = [ChannelMenu.Create()]
            }));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Showing the channel menu failed for guild {GuildId}", guildId);
            await RespondAsync(EphemeralMessage.Create("Something went wrong. Please try again later."));
        }
    }
}
