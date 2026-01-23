```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean       | Error     | StdDev    | Gen0      | Gen1      | Gen2     | Allocated |
|------------------------------- |-----------:|----------:|----------:|----------:|----------:|---------:|----------:|
| &#39;System.Text.Json Serialize&#39;   |  18.175 ms | 0.3268 ms | 0.2729 ms |  250.0000 |  250.0000 | 250.0000 |  15.85 MB |
| &#39;System.Text.Json Deserialize&#39; |  44.147 ms | 0.8804 ms | 0.8235 ms | 1750.0000 | 1666.6667 | 416.6667 |  11.35 MB |
| &#39;Newtonsoft.Json Serialize&#39;    |  45.265 ms | 0.8931 ms | 1.5641 ms | 3909.0909 | 2272.7273 | 636.3636 |  42.55 MB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 105.409 ms | 2.0612 ms | 2.3736 ms | 4750.0000 | 2000.0000 | 500.0000 |  34.36 MB |
| &#39;MessagePack Serialize&#39;        |   6.329 ms | 0.0801 ms | 0.0669 ms |  109.3750 |  109.3750 | 109.3750 |   2.71 MB |
| &#39;MessagePack Deserialize&#39;      |  25.364 ms | 0.4991 ms | 1.0418 ms | 1812.5000 | 1781.2500 | 468.7500 |     11 MB |
| &#39;protobuf-net Serialize&#39;       |  10.337 ms | 0.1646 ms | 0.1617 ms |  359.3750 |  343.7500 | 343.7500 |  11.68 MB |
| &#39;protobuf-net Deserialize&#39;     |  28.655 ms | 0.5642 ms | 1.2266 ms | 1843.7500 | 1812.5000 | 468.7500 |  11.15 MB |
