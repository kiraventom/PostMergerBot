using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Extensions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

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
    private long _lastUserId;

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
            _inputs.Add(input);
            _lastUserId = input.UserId;
            // Reset timer (5s delay)
            _timer.Change(5000, Timeout.Infinite);
        }
    }

    private async void TimerCallback(object state)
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
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }).ToList();

                // Send media group
                await client.SendMediaGroupAsync(
                    chatId: config.ChannelId,
                    media: mediaGroup);
            }
            else if (!string.IsNullOrEmpty(combinedText))
            {
                // Send text message
                await sender.Send(config.ChannelId, combinedText);
            }

            // Send silent confirmation to original sender
            await client.SendTextMessageAsync(
                chatId: lastUserId,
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
