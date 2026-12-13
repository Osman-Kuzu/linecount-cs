# linecount-cs
linecount-cs counts lines in one or more local text files.
## What it does
The program accepts one or more local file paths and prints one line per input in the format `<file> <lines>`, preserving each path exactly as passed. Blank lines count as lines, an empty file has zero lines, a final line without a trailing newline counts when it has content, and both CRLF and LF line endings are handled. It stops at the first unreadable file, writes the error to stderr, and returns exit code 1; no arguments prints usage to stderr and returns exit code 2; successful runs return 0. It does not access network files or remote services.
## Quick start
```
dotnet build linecount-cs.csproj -c Release
```
```
dotnet run --project linecount-cs.csproj -c Release -- sample.txt
```
```
sample.txt 3
```
The output reports the number of counted lines for `sample.txt`.
## Tests
```
dotnet run --project tests/tests.csproj -c Release
```
.NET 8 base class library only, with no NuGet packages.
## Roadmap
Further work is tracked in [ROADMAP.md](ROADMAP.md), including optional recursive directory input.
