using LineCountApp;

if (args.Length == 0)
{
    Console.Error.WriteLine("Usage: linecount-cs <file>...");
    return 2;
}

foreach (var path in args)
{
    try
    {
        Console.WriteLine($"{path} {LineCount.CountFile(path)}");
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
    {
        Console.Error.WriteLine($"Unable to read '{path}': {ex.Message}");
        return 1;
    }
}

return 0;
