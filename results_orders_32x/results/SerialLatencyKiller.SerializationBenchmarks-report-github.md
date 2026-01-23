```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean      | Error    | StdDev   | Gen0      | Gen1      | Gen2     | Allocated |
|------------------------------- |----------:|---------:|---------:|----------:|----------:|---------:|----------:|
| &#39;System.Text.Json Serialize&#39;   |  36.83 ms | 0.486 ms | 0.454 ms |  142.8571 |  142.8571 | 142.8571 |  31.82 MB |
| &#39;System.Text.Json Deserialize&#39; |  88.03 ms | 1.740 ms | 1.709 ms | 3166.6667 | 3000.0000 | 500.0000 |   22.7 MB |
| &#39;Newtonsoft.Json Serialize&#39;    |  87.56 ms | 1.645 ms | 1.615 ms | 7500.0000 | 4166.6667 | 833.3333 |  85.32 MB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 220.45 ms | 4.377 ms | 9.233 ms | 9000.0000 | 3666.6667 | 666.6667 |  68.72 MB |
| &#39;MessagePack Serialize&#39;        |  12.73 ms | 0.252 ms | 0.290 ms |   78.1250 |   78.1250 |  78.1250 |   5.42 MB |
| &#39;MessagePack Deserialize&#39;      |  55.88 ms | 1.088 ms | 1.117 ms | 3300.0000 | 3200.0000 | 600.0000 |  22.01 MB |
| &#39;protobuf-net Serialize&#39;       |  20.24 ms | 0.389 ms | 0.325 ms |  375.0000 |  375.0000 | 375.0000 |  23.37 MB |
| &#39;protobuf-net Deserialize&#39;     |  64.05 ms | 1.279 ms | 2.913 ms | 3222.2222 | 3111.1111 | 555.5556 |  22.31 MB |
