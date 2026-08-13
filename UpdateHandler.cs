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
            input.MediaType = "photo";
            input.MediaFileId = message.Photo.Last().FileId;
            input.Caption = message.Caption;
        }
        else if (message.Document != null)
        {
            input.MediaType = "document";
            input.MediaFileId = message.Document.FileId;
            input.Caption = message.Caption;
        }
        else
        {
            input.Text = message.Text;
        }

        listener.AddInput(input);
    }
}

