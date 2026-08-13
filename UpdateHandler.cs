using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;

namespace PostMergerBot;

public class UpdateHandler(ILogger<UpdateHandler> logger,  Config config, MessageSender sender)
{
    public async Task HandleUpdate(Update update)
    {
        if (update.Message is not Message { From: {} } message)
        {
            logger.LogInformation("Not message");
            return;
        }

        if (!config.WhitelistIds.Contains(message.From.Id))
        {
            logger.LogInformation("{id} is not one of [ {ids} ]", message.From.Id, string.Join(", ", config.WhitelistIds.Select(i => i.ToString())));
            return;
        }

    }
}

