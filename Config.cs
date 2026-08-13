using System.Text.Json;

namespace PostMergerBot;

public class Config(string token, string username, long channelId, IReadOnlyCollection<long> whitelistIds, string proxyAddress = null)
{
    /// <summary>
    /// Telegram bot token. Received from <a href="https://t.me/BotFather">BotFather</a>
    /// </summary>
    public string Token { get; } = token;

    /// <summary>
    /// Telegram username, without @
    /// </summary>
    public string Username { get; } = username;
    
    /// <summary>
    /// ChannelID
    /// </summary>
    public long ChannelId { get; } = channelId;

    /// <summary>
    /// Ids that are allowed to use bot
    /// </summary>
    public IReadOnlyCollection<long> WhitelistIds { get; } = whitelistIds;

    /// <summary>
    /// HTTP proxy address. Optional
    /// </summary>
    public string ProxyAddress { get; } = proxyAddress;

    public static Config Load(string filepath)
    {
        using var configFile = File.OpenRead(filepath);
        return JsonSerializer.Deserialize<Config>(configFile, Common.JsonOptions);
    }

    public void Save(string filepath)
    {
        using var configFile = File.Create(filepath);
        JsonSerializer.Serialize<Config>(configFile, this, Common.JsonOptions);
    }
}

