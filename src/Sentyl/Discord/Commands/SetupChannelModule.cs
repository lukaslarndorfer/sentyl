using NetCord;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;
using Sentyl.Persistence;

namespace Sentyl.Discord.Commands;

public class SetupChannelModule(IGuildConfigStore configStore, ILogger<SetupChannelModule> logger) : ComponentInteractionModule<ChannelMenuInteractionContext>
{
    [ComponentInteraction(ChannelMenu.CustomId)]
    public async Task SelectChannelAsync()
    {
        if (Context.Interaction.GuildId is not { } guildId)
        {
            await RespondAsync(EphemeralMessage.Create("/setup only works inside a server, not in direct messages."));
            return;
        }

        if (!ManageGuildCheck.HasManageGuild(Context.Interaction))
        {
            await RespondAsync(EphemeralMessage.Create("You need the **Manage Server** permission to set up Sentyl."));
            return;
        }

        ulong channelId = Context.SelectedValues[0].Id;

        try
        {
            GuildConfig? config = await configStore.GetAsync(guildId, CancellationToken.None);
            if (config is null)
            {
                await RespondAsync(EphemeralMessage.Create("Run `/setup` first, then choose a channel."));
                return;
            }

            config.ChannelId = channelId;
            config.Enabled = true;
            await configStore.UpsertAsync(config, CancellationToken.None);

            // replaces the message with the menu, so the menu cannot be used twice
            await RespondAsync(InteractionCallback.ModifyMessage(message =>
            {
                message.Content = $"Done! Notifications will be posted in <#{channelId}>.";
                message.Components = [];
            }));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Saving the notification channel failed for guild {GuildId}", guildId);
            await RespondAsync(EphemeralMessage.Create("Something went wrong. Please try again later."));
        }
    }
}
