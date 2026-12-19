using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;

namespace Sentyl.Discord.Commands;

public class SetupModule : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("setup", "Setup the timetable polling bot",
                  DefaultGuildPermissions = Permissions.ManageGuild,
                  Contexts = [InteractionContextType.Guild])]
    public Task Setup()
        => RespondAsync(InteractionCallback.Modal(new("setup-modal", "Set up Untis")
        {
            new LabelProperties("Host", new TextInputProperties("host", TextInputStyle.Short)
            {
                Placeholder = "school.webuntis.com",
                MaxLength = 120,
                Required = true
            }),
            new LabelProperties("School", new TextInputProperties("school", TextInputStyle.Short)
            {
                Placeholder = "Value of ?school= in your WebUntis URL",
                MaxLength = 120,
                Required = true
            }),
            new LabelProperties("Username", new TextInputProperties("username", TextInputStyle.Short)
            {
                MaxLength = 120,
                Required = true
            }),
            new LabelProperties("Password", new TextInputProperties("password", TextInputStyle.Short)
            {
                MaxLength = 200,
                Required = true
            })
        }));

}
