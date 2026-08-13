using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace PostMergerBot;

public class InputListener : IDisposable
{
    private readonly List<Input> _inputs = new();
    private readonly object _lock = new();
    private readonly Config _config;
    private readonly MessageSender _sender;
    private readonly ITelegramBotClient _client;
    private readonly ILogger<InputListener> _logger;
    private readonly Timer _timer;
    private long _lastUserId;

    public InputListener(Config config, MessageSender sender, ITelegramBotClient client, ILogger<InputListener> logger)
    {
        _config = config;
        _sender = sender;
        _client = client;
        _logger = logger;
        _timer = new Timer(TimerCallback, null, Timeout.Infinite, Timeout.Infinite);
    }

    public void AddInput(Input input)
    {
        lock (_lock)
        {
            _inputs.Add(input);
            _lastUserId = input.UserId;
            // Reset timer (5s delay)
            _timer.Change(5000, Timeout.Infinite);
        }
    }

    private async void TimerCallback(object? state)
    {
        List<Input> inputsToSend;
        long lastUserId;
        lock (_lock)
        {
            if (_inputs.Count == 0) return;
            inputsToSend = new List<Input>(_inputs);
            lastUserId = _lastUserId;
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
                var mediaGroup = mediaInputs.Select(input => input.MediaType switch
                {
                    MediaType.Photo => new InputMediaPhoto(new InputMedia(input.MediaFileId)),
                    MediaType.Document => new InputMediaDocument(new InputMedia(input.MediaFileId)),
                    _ => throw new ArgumentOutOfRangeException()
                }).ToList<IAlbumInputMedia>();

                // Set caption on first media item
                if (!string.IsNullOrEmpty(combinedText))
                {
                    mediaGroup[0].Caption = combinedText;
                }

                // Send media group
                await _client.SendMediaGroupAsync(
                    chatId: _config.ChannelId,
                    media: mediaGroup);
            }
            else if (!string.IsNullOrEmpty(combinedText))
            {
                // Send text message
                await _sender.Send(_config.ChannelId, combinedText);
            }

            // Send silent confirmation to original sender
            await _client.SendTextMessageAsync(
                chatId: lastUserId,
                text: "sent",
                disableNotification: true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing inputs");
        }
    }

    public void Dispose() => _timer?.Dispose();
}
