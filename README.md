# Parquet.Net v6 repro

Minimal repro for a parquet read regression against `test.parquet` using .NET 10 file-based apps and `ParquetSerializer.DeserializeAsync<T>` in both versions.

## Layout

- `V5.cs`: uses `Parquet.Net 5.6.0`
- `V6.cs`: uses `Parquet.Net 6.0.0`
- `test.parquet`: shared sample parquet file

## Run

```powershell
dotnet run --file .\V5.cs
dotnet run --file .\V6.cs
```

## Expected result

- `V5.cs` succeeds.
- `V6.cs` fails with `failed to read column 'Normal'`.
