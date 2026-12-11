using System.Text.Json;

namespace LiteEmu;

public static class Config
{
    public static string Dir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LiteEmu");
    public static string ToolsDir => Path.Combine(Dir, "tools");
    public static string DisksDir => Path.Combine(Dir, "disks");
    static string FilePath => Path.Combine(Dir, "config.json");

    public static AppConfig Current { get; private set; } = new();

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
                Current = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(FilePath)) ?? new AppConfig();
        }
        catch { Current = new AppConfig(); }
    }

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath,
                JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}

public static class Log
{
    public static event Action<string>? Line;
    public static void Write(string s) => Line?.Invoke($"[{DateTime.Now:HH:mm:ss}] {s}");
}
