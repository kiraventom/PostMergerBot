using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace PostMergerBot;

public class InputListener : IDisposable
{
    private readonly Config config;
    private readonly MessageSender sender;
    private readonly ITelegramBotClient client;
    private readonly ILogger<InputListener> logger;
    private readonly List<Input> _inputs = new();
    private readonly object _lock = new();
    private readonly Timer _timer;
    private long _batchUserId;

    public InputListener(Config config, MessageSender sender, ITelegramBotClient client, ILogger<InputListener> logger)
    {
        this.config = config;
        this.sender = sender;
        this.client = client;
        this.logger = logger;
        _timer = new Timer(TimerCallback, null, Timeout.Infinite, Timeout.Infinite);
    }


    public void AddInput(Input input)
    {
        lock (_lock)
        {
            if (_inputs.Count > 0 && input.UserId != _batchUserId)
            {
                logger.LogInformation("Discarded input from user {UserId} (batch user: {BatchUserId})", 
                    input.UserId, _batchUserId);
                return;
            }

            if (_inputs.Count == 0)
            {
                _batchUserId = input.UserId;
            }

            _inputs.Add(input);
            _timer.Change(5000, Timeout.Infinite);
        }
    }

    private async void TimerCallback(object state)
    {
        List<Input> inputsToSend;
        long batchUserId;
        lock (_lock)
        {
            if (_inputs.Count == 0) return;
            inputsToSend = new List<Input>(_inputs);
            batchUserId = _batchUserId;
            _inputs.Clear();
        }

        try
        {
            // Combine text inputs
            var combinedText = string.Join("\n", inputsToSend
                .Select(i => i.Text)
                .Where(t => !string.IsNullOrEmpty(t)));
            
            // Group media inputs
            var mediaInputs = inputsToSend
                .Where(i => i.MediaType != MediaType.None)
                .ToList();

            if (mediaInputs.Count > 0)
            {
                // Create media group
                var mediaGroup = mediaInputs.Select<Input, IAlbumInputMedia>(input => {
                    switch (input.MediaType)
                    {
                        case MediaType.Photo:
                            return new InputMediaPhoto(new InputFileId(input.MediaFileId)) 
                            { 
                                Caption = mediaInputs.IndexOf(input) == 0 ? combinedText : null 
                            };
                        case MediaType.Document:
                            return new InputMediaDocument(new InputFileId(input.MediaFileId)) 
                            { 
                                Caption = mediaInputs.IndexOf(input) == 0 ? combinedText : null 
                            };
                        case MediaType.Video:
                            return new InputMediaVideo(new InputFileId(input.MediaFileId)) 
                            { 
                                Caption = mediaInputs.IndexOf(input) == 0 ? combinedText : null 
                            };
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }).ToList();

                // Send media group
                await client.SendMediaGroup(
                    chatId: config.ChannelId,
                    media: mediaGroup);
            }
            else if (!string.IsNullOrEmpty(combinedText))
            {
                // Send text message
                await sender.Send(config.ChannelId, combinedText);
            }

            // Send silent confirmation to original sender
            await client.SendMessage(
                chatId: batchUserId,
                text: "sent",
                disableNotification: true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing inputs");
        }
    }

    public void Dispose() => _timer?.Dispose();
}
