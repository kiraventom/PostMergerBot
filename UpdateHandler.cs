using Microsoft.Extensions.Logging;
using System.Linq;
using Telegram.Bot.Types;

namespace PostMergerBot;

public class UpdateHandler(ILogger<UpdateHandler> logger,  Config config, MessageSender sender, InputListener listener)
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

        var input = new Input();
        if (message.Photo != null && message.Photo.Length > 0)
        {
            input.MediaType = MediaType.Photo;
            input.MediaFileId = message.Photo.Last().FileId;
            input.Caption = message.Caption ?? string.Empty;
        }
        else if (message.Document != null)
        {
            input.MediaType = MediaType.Document;
            input.MediaFileId = message.Document.FileId;
            input.Caption = message.Caption ?? string.Empty;
        }
        else
        {
            input.Text = message.Text ?? string.Empty;
        }

        listener.AddInput(input);
    }
}

