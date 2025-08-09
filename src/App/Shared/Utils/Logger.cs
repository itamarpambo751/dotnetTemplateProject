using System.Text.Json;

namespace Application.Shared.Utils
{
  public static class ConsoleLoggerJsonSerializerOptions
  {
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
      WriteIndented = true
    };

    public static void Log(object ob)
    {
      Console.WriteLine(JsonSerializer.Serialize(ob, _jsonOptions));
    }
  }
}