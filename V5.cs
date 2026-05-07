#!/usr/bin/env dotnet

#:package Parquet.Net@5.6.0

using Parquet.Serialization;

string path = Path.GetFullPath("test.parquet");

var result = await ParquetSerializer.DeserializeAsync<Row>(path);
Console.WriteLine($"Succeeded. Rows read: {result.Count}");

internal class Row {
    public long Normal { get; init; }
}
