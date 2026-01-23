```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean      | Error     | StdDev    | Gen0      | Gen1      | Gen2     | Allocated |
|------------------------------- |----------:|----------:|----------:|----------:|----------:|---------:|----------:|
| &#39;System.Text.Json Serialize&#39;   |  9.112 ms | 0.1784 ms | 0.1753 ms |  171.8750 |  171.8750 | 171.8750 |   7.88 MB |
| &#39;System.Text.Json Deserialize&#39; | 16.687 ms | 0.3246 ms | 0.4655 ms |  687.5000 |  562.5000 |        - |   5.68 MB |
| &#39;Newtonsoft.Json Serialize&#39;    | 23.197 ms | 0.5199 ms | 1.5329 ms | 2250.0000 | 1343.7500 | 593.7500 |  21.19 MB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 49.226 ms | 0.8361 ms | 1.2514 ms | 2300.0000 |  900.0000 | 200.0000 |  17.18 MB |
| &#39;MessagePack Serialize&#39;        |  3.998 ms | 0.1808 ms | 0.5330 ms |  128.9063 |  128.9063 | 128.9063 |   1.35 MB |
| &#39;MessagePack Deserialize&#39;      |  6.136 ms | 0.1199 ms | 0.1063 ms |  687.5000 |  632.8125 |        - |    5.5 MB |
| &#39;protobuf-net Serialize&#39;       |  5.428 ms | 0.1060 ms | 0.1134 ms |  445.3125 |  429.6875 | 429.6875 |   5.83 MB |
| &#39;protobuf-net Deserialize&#39;     |  8.089 ms | 0.1407 ms | 0.3175 ms |  687.5000 |  578.1250 |        - |   5.58 MB |
