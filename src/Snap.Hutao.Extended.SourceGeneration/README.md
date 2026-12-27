# Snap.Hutao.Extended.SourceGeneration

The Extended client and its database model consume this project as a Roslyn analyzer. It generates C# for the application's namespaces, resource accessors, dependency injection, manifest version and WinUI bindings. The generated code uses the root namespace `Snap.Hutao.Extended` even when the consuming assembly is `Snap.Hutao.Extended.Database.Model`.

Both projects reference the analyzer with `OutputItemType="Analyzer"` and `ReferenceOutputAssembly="false"`. The compiler supplies Roslyn through the .NET 11 SDK. The client does not ship the generator or its compiler dependencies.

## Local verification

From this directory, run the tests with the same SDK used for the client.

```powershell
dotnet build Snap.Hutao.Extended.SourceGeneration.csproj -c Release
dotnet run --project tests/Snap.Hutao.Extended.SourceGeneration.Tests.csproj -c Release
```

The regression checks compile sample WinUI contracts in memory and verify generated resource and version names.

## Origin

Adapted from [Snap.Hutao.Remastered.SourceGeneration 1.3.19](https://github.com/SnapHutaoRemasteringProject/Snap.Hutao.Remastered.SourceGeneration/tree/70dbd14945de4e8c08f62217681d11b8801a1afd). The upstream NuGet package identifies this revision and declares the [MIT license](LICENSE). Source notices are retained. The disabled salt generator is omitted.
