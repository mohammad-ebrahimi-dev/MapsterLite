# MapsterLite

MapsterLite is a small .NET object-mapping library. Its current `Mapper.Map<TDestination>(object source)` implementation copies public properties when source and destination property names and types match, and the destination property is writable.

## Requirements

- .NET 8 SDK

## Try the sample

From the repository root:

```sh
dotnet run --project MapsterLite.Sample/MapsterLite.Sample.csproj
```

The sample project references the library project directly and maps a `UserDto` instance.

## Use the library project

Add a project reference to `MapsterLite/MapsterLite.csproj` from your application:

```sh
dotnet add <path-to-your-project.csproj> reference MapsterLite/MapsterLite.csproj
```

Then use the mapper:

```csharp
using MapsterLite;

var mapper = new Mapper();
var destination = mapper.Map<Destination>(source);
```

The destination type must be instantiable by `Activator.CreateInstance<TDestination>()` (normally, it needs a public parameterless constructor).

## Project status

The repository targets .NET 8 and declares package ID `MapsterLite`, version `0.1.0`, with MIT package metadata. The current implementation is intentionally limited: it matches properties by exact name and type. It does not currently provide custom mappings, type conversions, nested mapping, or configuration APIs. The solution also contains a `MapsterLite.DependencyInjection` project, which currently has no implementation files.
