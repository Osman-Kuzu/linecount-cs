namespace LineCountApp;

public static class LineCount
{
    public static int CountLines(string text)
    {
        using var reader = new StringReader(text);
        var count = 0;

        while (reader.ReadLine() is not null)
        {
            count++;
        }

        return count;
    }

    public static int CountFile(string path)
    {
        return CountLines(File.ReadAllText(path));
    }
}
