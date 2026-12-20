using Microsoft.Extensions.Logging;
using NetCord;
using NetCord.Rest;
using NetCord.Services.ComponentInteractions;
using Sentyl.Persistence;
using Sentyl.Security;
using Sentyl.Untis.Client;

namespace Sentyl.Discord.Commands;

public class SetupModalModule(
    IUntisCredentialsValidator untisCredentialsValidator,
    IGuildConfigStore configStore,
    ISecretProtector protector,
    ILogger<SetupModalModule> logger) : ComponentInteractionModule<ModalInteractionContext>
{
    [ComponentInteraction("setup-modal")]
    public async Task SetupAsync()
    {
        await RespondAsync(InteractionCallback.DeferredMessage(MessageFlags.Ephemeral));

        if (Context.Interaction.GuildId is not { } guildId)
        {
            await ReplyAsync("/setup only works inside a server, not in direct messages.");
            return;
        }

        if (!ManageGuildCheck.HasManageGuild(Context.Interaction))
        {
            await ReplyAsync("You need the **Manage Server** permission to set up Sentyl.");
            return;
        }

        try
        {
            // the text inputs are wrapped in labels
            var inputs = Context.Interaction.Data.Components
                                .OfType<Label>()
                                .Select(label => label.Component)
                                .OfType<TextInput>()
                                .ToDictionary(t => t.CustomId, t => t.Value);

            string host = inputs.GetValueOrDefault("host", "");
            string school = inputs.GetValueOrDefault("school", "");
            string user = inputs.GetValueOrDefault("username", "");
            string password = inputs.GetValueOrDefault("password", "");

            if (!UntisCredentials.TryCreate(host, school, user, password, out UntisCredentials? credentials, out string? error))
            {
                await ReplyAsync(error);
                return;
            }

            UntisCredentialsCheck result = await untisCredentialsValidator.CheckAsync(credentials, CancellationToken.None);

            if (result == UntisCredentialsCheck.Valid)
            {
                // a repeated setup must not drop the channel (and enabled state) that was already chosen
                GuildConfig? existing = await configStore.GetAsync(guildId, CancellationToken.None);

                GuildConfig config = new()
                {
                    GuildId = guildId,
                    UntisHost = credentials.Host,
                    UntisSchool = credentials.School,
                    UntisUser = credentials.User,
                    UntisPasswordEncrypted = protector.Protect(credentials.Password),
                    ChannelId = existing?.ChannelId,
                    Enabled = existing?.Enabled ?? false
                };
                await configStore.UpsertAsync(config, CancellationToken.None);
            }

            string reply = result switch
            {
                UntisCredentialsCheck.Valid => "Logged in to Untis and saved your credentials. Now choose the channel for notifications:",
                UntisCredentialsCheck.InvalidCredentials => "Untis rejected the username or password. Please check them and run `/setup` again.",
                UntisCredentialsCheck.SchoolNotFound => "Untis does not know this school. Use the value of `?school=` from your WebUntis URL and check the host.",
                UntisCredentialsCheck.Unreachable => "Untis could not be reached right now. Nothing was saved, please try again later.",
                _ => "Something unexpected happened. Nothing was saved, please try again later."
            };
            IEnumerable<IMessageComponentProperties>? components = null;
            if (result == UntisCredentialsCheck.Valid)
            {
                components = [ChannelMenu.Create()];
            }

            await ReplyAsync(reply, components);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Setup failed for guild {GuildId}", guildId);
            await ReplyAsync("Setup failed unexpectedly. Please try again later.");
        }
    }

    private Task ReplyAsync(string content, IEnumerable<IMessageComponentProperties>? components = null) =>
        Context.Interaction.ModifyResponseAsync(message =>
        {
            message.Content = content;
            message.Flags = MessageFlags.Ephemeral;
            message.Components = components;
        });
}
