# Release verification

Verification performed on 2026-08-05 with .NET SDK 10.0.100 on Windows.

## Successful commands

```text
dotnet restore
dotnet format --verify-no-changes
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
dotnet build src/DancingLinks.Cli/DancingLinks.Cli.csproj -c Release --no-restore -p:EnableAotAnalyzer=true -p:EnableTrimAnalyzer=true
```

Results:

- Release build: 0 warnings, 0 errors.
- Tests: 78 passed, 0 failed, 0 skipped.
- Native AOT/trimming analyzer-compatible build: 0 warnings, 0 errors.

## Native AOT environment limitation

The required command was run exactly:

```text
dotnet publish src/DancingLinks.Cli/DancingLinks.Cli.csproj -c Release -r linux-x64 --self-contained true -p:PublishAot=true
```

Restore and managed compilation succeeded, but native compilation could not run because the host is Windows and the target is Linux. The .NET 10 IL compiler reported:

```text
error : Cross-OS native compilation is not supported.
```

The repository CI performs the same `linux-x64` Native AOT publish on an Ubuntu runner with the native toolchain installed.
