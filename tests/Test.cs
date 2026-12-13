using LineCountApp;

var tempDirectory = Path.Combine(Path.GetTempPath(), $"linecount-cs-tests-{Guid.NewGuid():N}");
Directory.CreateDirectory(tempDirectory);

try
{
    TestSingleFile(tempDirectory);
    TestMultipleFiles(tempDirectory);
    TestEmptyFile(tempDirectory);
    TestFinalLineWithoutNewline(tempDirectory);
    TestBlankLinesCount(tempDirectory);
    Console.WriteLine("5 tests passed.");
    return 0;
}
finally
{
    if (Directory.Exists(tempDirectory))
    {
        Directory.Delete(tempDirectory, recursive: true);
    }
}

static void TestSingleFile(string directory)
{
    var path = Path.Combine(directory, "single.txt");
    File.WriteAllText(path, "one\r\ntwo\r\nthree\r\n");
    AssertEqual(3, LineCount.CountFile(path), "single file");
}

static void TestMultipleFiles(string directory)
{
    var first = Path.Combine(directory, "first.txt");
    var second = Path.Combine(directory, "second.txt");
    File.WriteAllText(first, "a\nb\n");
    File.WriteAllText(second, "c\n");
    AssertEqual(2, LineCount.CountFile(first), "first multiple file");
    AssertEqual(1, LineCount.CountFile(second), "second multiple file");
}

static void TestEmptyFile(string directory)
{
    var path = Path.Combine(directory, "empty.txt");
    File.WriteAllText(path, string.Empty);
    AssertEqual(0, LineCount.CountFile(path), "empty file");
}

static void TestFinalLineWithoutNewline(string directory)
{
    var path = Path.Combine(directory, "final-line.txt");
    File.WriteAllText(path, "first\nfinal");
    AssertEqual(2, LineCount.CountFile(path), "final line without newline");
}

static void TestBlankLinesCount(string directory)
{
    var path = Path.Combine(directory, "blank-lines.txt");
    File.WriteAllText(path, "first\n\nthird");
    AssertEqual(3, LineCount.CountFile(path), "blank lines");
}

static void AssertEqual(int expected, int actual, string name)
{
    if (expected != actual)
    {
        throw new InvalidOperationException($"{name}: expected {expected}, got {actual}");
    }
}
