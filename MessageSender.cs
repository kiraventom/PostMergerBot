using Microsoft.Extensions.Logging;
using Telegram.Bot;

namespace PostMergerBot;

public class MessageSender(ILogger<MessageSender> logger, ITelegramBotClient client)
{
    public async Task<int> Send(long chatId, string text)
    {
    }
}

