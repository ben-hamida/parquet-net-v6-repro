#!/usr/bin/env dotnet

#:package Parquet.Net@6.0.0

using Parquet.Serialization;

string path = Path.GetFullPath("test.parquet");

var result = await ParquetSerializer.DeserializeAsync<Row>(path);
Console.WriteLine($"Succeeded. Rows read: {result.Data.Count}");

internal class Row {
    public long Normal { get; init; }
}
