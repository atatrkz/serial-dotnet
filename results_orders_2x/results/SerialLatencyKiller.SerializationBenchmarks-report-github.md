```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean       | Error     | StdDev    | Gen0     | Gen1     | Gen2     | Allocated  |
|------------------------------- |-----------:|----------:|----------:|---------:|---------:|---------:|-----------:|
| &#39;System.Text.Json Serialize&#39;   | 2,293.4 μs |  31.59 μs |  29.55 μs | 210.9375 | 210.9375 | 210.9375 | 2000.27 KB |
| &#39;System.Text.Json Deserialize&#39; | 3,788.3 μs |  36.79 μs |  28.73 μs | 175.7813 | 101.5625 |        - | 1453.43 KB |
| &#39;Newtonsoft.Json Serialize&#39;    | 4,291.4 μs |  47.65 μs |  39.79 μs | 625.0000 | 515.6250 | 210.9375 | 5392.02 KB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 9,194.9 μs | 148.57 μs | 131.70 μs | 531.2500 | 375.0000 |        - | 4402.59 KB |
| &#39;MessagePack Serialize&#39;        |   810.3 μs |  12.58 μs |  11.76 μs |  36.1328 |  36.1328 |  36.1328 |  337.27 KB |
| &#39;MessagePack Deserialize&#39;      | 1,387.9 μs |  25.75 μs |  24.08 μs | 171.8750 | 115.2344 |        - | 1408.34 KB |
| &#39;protobuf-net Serialize&#39;       | 1,382.0 μs |  25.60 μs |  44.16 μs | 333.9844 | 318.3594 | 318.3594 | 1482.29 KB |
| &#39;protobuf-net Deserialize&#39;     | 1,817.8 μs |  36.33 μs |  37.31 μs | 173.8281 | 103.5156 |        - |  1427.6 KB |
