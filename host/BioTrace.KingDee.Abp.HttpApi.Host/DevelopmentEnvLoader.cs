namespace BioTrace.KingDee.Abp;

internal static class DevelopmentEnvLoader
{
    public static void LoadIfDevelopment()
    {
        if (!IsDevelopmentEnvironment())
        {
            return;
        }

        var cwd = Directory.GetCurrentDirectory();
        TryLoadEnvFile(Path.Combine(cwd, ".env"));
        TryLoadEnvFile(Path.Combine(cwd, "..", "..", ".env"));
    }

    private static bool IsDevelopmentEnvironment()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        return string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase);
    }

    private static void TryLoadEnvFile(string path)
    {
        var fullPath = Path.GetFullPath(path);
        if (!File.Exists(fullPath))
        {
            return;
        }

        foreach (var rawLine in File.ReadAllLines(fullPath))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = line[(separatorIndex + 1)..].Trim().Trim('"');
            if (string.IsNullOrEmpty(key) || Environment.GetEnvironmentVariable(key) is not null)
            {
                continue;
            }

            Environment.SetEnvironmentVariable(key, value);
        }
    }
}
