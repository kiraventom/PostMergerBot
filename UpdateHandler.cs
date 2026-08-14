using Microsoft.Extensions.Logging;
using System.Linq;
using Telegram.Bot.Types;

namespace PostMergerBot;

public class UpdateHandler(ILogger<UpdateHandler> logger, Config config, InputListener listener)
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

        // Ignore /start command
        if (message.Text == "/start" || message.Text == $"/start@{config.Username}")
        {
            logger.LogInformation("Ignoring /start command from user {id}", message.From.Id);
            return;
        }

        bool isForwarded = message.ForwardOrigin != null;

        Input input;
        if (message.Photo != null && message.Photo.Length > 0)
        {
            input = new Input(
                UserId: message.From.Id,
                MediaType: MediaType.Photo,
                MediaFileId: message.Photo.Last().FileId
            )
            {
                Caption = isForwarded ? string.Empty : (message.Caption ?? string.Empty)
            };
        }
        else if (message.Document != null)
        {
            input = new Input(
                UserId: message.From.Id,
                MediaType: MediaType.Document,
                MediaFileId: message.Document.FileId
            )
            {
                Caption = isForwarded ? string.Empty : (message.Caption ?? string.Empty)
            };
        }
        else if (message.Video != null)
        {
            input = new Input(
                UserId: message.From.Id,
                MediaType: MediaType.Video,
                MediaFileId: message.Video.FileId
            )
            {
                Caption = isForwarded ? string.Empty : (message.Caption ?? string.Empty)
            };
        }
        else
        {
            input = new Input(
                UserId: message.From.Id,
                Text: isForwarded ? string.Empty : (message.Text ?? string.Empty)
            );
        }

        listener.AddInput(input);
    }
}

