```

BenchmarkDotNet v0.14.0, Windows 11 (10.0.26200.7623)
AMD Ryzen 5 5600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.102
  [Host] : .NET 10.0.2 (10.0.225.61305), X64 RyuJIT AVX2

Toolchain=InProcessEmitToolchain  

```
| Method                         | Mean      | Error     | StdDev    | Gen0      | Gen1      | Gen2     | Allocated   |
|------------------------------- |----------:|----------:|----------:|----------:|----------:|---------:|------------:|
| &#39;System.Text.Json Serialize&#39;   |  4.480 ms | 0.0803 ms | 0.0956 ms |  195.3125 |  195.3125 | 195.3125 |  4024.39 KB |
| &#39;System.Text.Json Deserialize&#39; |  7.842 ms | 0.0715 ms | 0.0597 ms |  343.7500 |  265.6250 |        - |  2906.21 KB |
| &#39;Newtonsoft.Json Serialize&#39;    |  9.808 ms | 0.1707 ms | 0.4406 ms | 1375.0000 | 1281.2500 | 546.8750 | 10824.86 KB |
| &#39;Newtonsoft.Json Deserialize&#39;  | 21.260 ms | 0.3967 ms | 0.5938 ms | 1062.5000 |  906.2500 |        - |  8800.46 KB |
| &#39;MessagePack Serialize&#39;        |  1.672 ms | 0.0304 ms | 0.0284 ms |   31.2500 |   31.2500 |  31.2500 |   684.78 KB |
| &#39;MessagePack Deserialize&#39;      |  2.827 ms | 0.0563 ms | 0.0526 ms |  343.7500 |  308.5938 |        - |  2816.63 KB |
| &#39;protobuf-net Serialize&#39;       |  2.687 ms | 0.0437 ms | 0.0365 ms |  152.3438 |  136.7188 | 136.7188 |  2973.79 KB |
| &#39;protobuf-net Deserialize&#39;     |  3.919 ms | 0.0771 ms | 0.0946 ms |  347.6563 |  265.6250 |        - |  2855.03 KB |
