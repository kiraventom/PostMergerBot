using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Telegram.Bot;
using static System.Environment;

namespace PostMergerBot;

public static class Common
{
    public static JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true, AllowTrailingCommas = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
namespace PostMergerBot;

public static class Common
{
    public static JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true, AllowTrailingCommas = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}

