```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean       | Error    | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------------------------------- |-----------:|---------:|----------:|---------:|---------:|---------:|-----------:|
| &#39;System.Text.Json Serialize&#39;   | 1,171.7 μs |  7.47 μs |   6.62 μs | 179.6875 | 179.6875 | 179.6875 |  987.75 KB |
| &#39;System.Text.Json Deserialize&#39; | 1,817.0 μs | 11.33 μs |   8.85 μs |  87.8906 |  39.0625 |        - |  727.04 KB |
| &#39;Newtonsoft.Json Serialize&#39;    | 2,227.6 μs | 36.35 μs |  34.00 μs | 390.6250 | 320.3125 | 187.5000 | 2676.08 KB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 4,570.7 μs | 89.99 μs | 134.69 μs | 265.6250 | 101.5625 |        - | 2203.64 KB |
| &#39;MessagePack Serialize&#39;        |   446.9 μs |  8.72 μs |  11.03 μs |  47.3633 |  47.3633 |  47.3633 |  163.54 KB |
| &#39;MessagePack Deserialize&#39;      |   663.6 μs | 12.68 μs |  15.09 μs |  85.9375 |  34.1797 |        - |   704.2 KB |
| &#39;protobuf-net Serialize&#39;       |   692.6 μs | 10.19 μs |   9.03 μs | 152.3438 | 136.7188 | 135.7422 |  738.05 KB |
| &#39;protobuf-net Deserialize&#39;     |   894.1 μs | 12.53 μs |  11.72 μs |  86.9141 |  48.8281 |        - |  713.89 KB |
