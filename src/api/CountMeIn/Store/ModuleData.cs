using Microsoft.Extensions.Configuration;

namespace CountMeIn.Store;

/// <summary>The module's own folder on the host's data disk, beside its streams, for what must not be in an event: the notification key
/// pair, and the browsers' notification addresses (which are deleted when someone stops).</summary>
public sealed class ModuleData(string root)
{
    /// <summary>The data folder the shared host's stores use; config "CountMeIn:DataPath" overrides it (tests).</summary>
    public static ModuleData From(IConfiguration config)
    {
        var overridden = config["CountMeIn:DataPath"];
        var baseDir = !string.IsNullOrWhiteSpace(overridden) ? overridden
            : Environment.GetEnvironmentVariable("EVENT_STORE_DATA_PATH")
              ?? (Environment.GetEnvironmentVariable("HOME") is string home ? Path.Combine(home, "data") : "data");
        return new ModuleData(Path.Combine(baseDir, CountMeInModule.Module, "private"));
    }

    public string Folder(string name = "")
    {
        var dir = Path.Combine(root, name);
        Directory.CreateDirectory(dir);
        return dir;
    }

    /// <summary>Whole file or none, readable by the host only.</summary>
    public static void Write(string path, string text)
    {
        var tmp = $"{path}.{Guid.NewGuid():N}.tmp";
        File.WriteAllText(tmp, text);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(tmp, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        File.Move(tmp, path, overwrite: true);
    }
}
