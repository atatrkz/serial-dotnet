// Project by Ata Türköz (150180011)
// The Serial Latency-Killer - Serialization Benchmark Suite

using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Csv;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using MessagePack;
using Newtonsoft.Json;
using ProtoBuf;

namespace SerialLatencyKiller;

#region POCO Classes

/// <summary>
/// Represents a Northwind order with nested order details.
/// Optimized for all serialization libraries.
/// </summary>
[MessagePackObject]
[ProtoContract]
public sealed class Order
{
    [Key(0)]
    [ProtoMember(1)]
    [JsonPropertyName("entityId")]
    public int EntityId { get; set; }

    [Key(1)]
    [ProtoMember(2)]
    [JsonPropertyName("customerId")]
    public int CustomerId { get; set; }

    [Key(2)]
    [ProtoMember(3)]
    [JsonPropertyName("employeeId")]
    public int EmployeeId { get; set; }

    [Key(3)]
    [ProtoMember(4)]
    [JsonPropertyName("orderDate")]
    public string? OrderDate { get; set; }

    [Key(4)]
    [ProtoMember(5)]
    [JsonPropertyName("requiredDate")]
    public string? RequiredDate { get; set; }

    [Key(5)]
    [ProtoMember(6)]
    [JsonPropertyName("shippedDate")]
    public string? ShippedDate { get; set; }

    [Key(6)]
    [ProtoMember(7)]
    [JsonPropertyName("shipperId")]
    public int ShipperId { get; set; }

    [Key(7)]
    [ProtoMember(8)]
    [JsonPropertyName("freight")]
    public decimal Freight { get; set; }

    [Key(8)]
    [ProtoMember(9)]
    [JsonPropertyName("shipName")]
    public string? ShipName { get; set; }

    [Key(9)]
    [ProtoMember(10)]
    [JsonPropertyName("shipAddress")]
    public string? ShipAddress { get; set; }

    [Key(10)]
    [ProtoMember(11)]
    [JsonPropertyName("shipCity")]
    public string? ShipCity { get; set; }

    [Key(11)]
    [ProtoMember(12)]
    [JsonPropertyName("shipRegion")]
    public string? ShipRegion { get; set; }

    [Key(12)]
    [ProtoMember(13)]
    [JsonPropertyName("shipPostalCode")]
    public string? ShipPostalCode { get; set; }

    [Key(13)]
    [ProtoMember(14)]
    [JsonPropertyName("shipCountry")]
    public string? ShipCountry { get; set; }

    [Key(14)]
    [ProtoMember(15)]
    [JsonPropertyName("orderDetails")]
    public List<OrderDetail> OrderDetails { get; set; } = new();
}

/// <summary>
/// Represents order line item details.
/// </summary>
[MessagePackObject]
[ProtoContract]
public sealed class OrderDetail
{
    [Key(0)]
    [ProtoMember(1)]
    [JsonPropertyName("entityId")]
    public int EntityId { get; set; }

    [Key(1)]
    [ProtoMember(2)]
    [JsonPropertyName("orderId")]
    public int OrderId { get; set; }

    [Key(2)]
    [ProtoMember(3)]
    [JsonPropertyName("productId")]
    public int ProductId { get; set; }

    [Key(3)]
    [ProtoMember(4)]
    [JsonPropertyName("unitPrice")]
    public decimal UnitPrice { get; set; }

    [Key(4)]
    [ProtoMember(5)]
    [JsonPropertyName("quantity")]
    public short Quantity { get; set; }

    [Key(5)]
    [ProtoMember(6)]
    [JsonPropertyName("discount")]
    public float Discount { get; set; }
}

/// <summary>
/// Root container matching the Northwind JSON structure.
/// Used only for initial deserialization of the data file.
/// </summary>
public sealed class NorthwindData
{
    [JsonPropertyName("SalesOrder")]
    public List<SalesOrderRaw> SalesOrder { get; set; } = new();

    [JsonPropertyName("OrderDetail")]
    public List<OrderDetail> OrderDetail { get; set; } = new();
}

/// <summary>
/// Raw sales order from JSON (without nested details).
/// </summary>
public sealed class SalesOrderRaw
{
    [JsonPropertyName("entityId")]
    public int EntityId { get; set; }

    [JsonPropertyName("customerId")]
    public int CustomerId { get; set; }

    [JsonPropertyName("employeeId")]
    public int EmployeeId { get; set; }

    [JsonPropertyName("orderDate")]
    public string? OrderDate { get; set; }

    [JsonPropertyName("requiredDate")]
    public string? RequiredDate { get; set; }

    [JsonPropertyName("shippedDate")]
    public string? ShippedDate { get; set; }

    [JsonPropertyName("shipperId")]
    public int ShipperId { get; set; }

    [JsonPropertyName("freight")]
    public decimal Freight { get; set; }

    [JsonPropertyName("shipName")]
    public string? ShipName { get; set; }

    [JsonPropertyName("shipAddress")]
    public string? ShipAddress { get; set; }

    [JsonPropertyName("shipCity")]
    public string? ShipCity { get; set; }

    [JsonPropertyName("shipRegion")]
    public string? ShipRegion { get; set; }

    [JsonPropertyName("shipPostalCode")]
    public string? ShipPostalCode { get; set; }

    [JsonPropertyName("shipCountry")]
    public string? ShipCountry { get; set; }
}

#endregion

#region Benchmark Class

/// <summary>
/// Benchmarks comparing serialization performance across 4 libraries:
/// System.Text.Json, Newtonsoft.Json, MessagePack, and protobuf-net.
/// </summary>
[MemoryDiagnoser]
public class SerializationBenchmarks
{
    // Set from command line args in Main()
    public static string JsonFileName = "orders.json";

    // Data to serialize
    private List<Order> _orders = null!;

    // Pre-serialized data for deserialization benchmarks
    private string _jsonString = null!;
    private byte[] _messagePackBytes = null!;
    private byte[] _protobufBytes = null!;

    // Cached options for System.Text.Json (used in benchmarks)
    private static readonly JsonSerializerOptions StjOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // Options for reading the source JSON file (PascalCase property names)
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // Cached settings for Newtonsoft.Json
    private static readonly JsonSerializerSettings NewtonsoftSettings = new()
    {
        NullValueHandling = NullValueHandling.Ignore
    };

    [GlobalSetup]
    public void Setup()
    {
        // Step 1: Read file into memory (not measured in benchmarks)
        // Find the orders.json file - try multiple locations
        var filePath = FindOrdersJson();
        Console.WriteLine($"Loading data from: {filePath}");
        var jsonContent = File.ReadAllText(filePath);

        // Step 2: Parse the raw Northwind data structure (use case-insensitive options)
        var northwindData = System.Text.Json.JsonSerializer.Deserialize<NorthwindData>(jsonContent, ReadOptions);

        if (northwindData == null)
        {
            throw new InvalidOperationException("Failed to load orders.json");
        }

        // Step 3: Build a lookup for OrderDetails by OrderId
        var detailsByOrderId = northwindData.OrderDetail
            .GroupBy(d => d.OrderId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Step 4: Transform to nested Order structure
        _orders = northwindData.SalesOrder.Select(raw => new Order
        {
            EntityId = raw.EntityId,
            CustomerId = raw.CustomerId,
            EmployeeId = raw.EmployeeId,
            OrderDate = raw.OrderDate,
            RequiredDate = raw.RequiredDate,
            ShippedDate = raw.ShippedDate,
            ShipperId = raw.ShipperId,
            Freight = raw.Freight,
            ShipName = raw.ShipName,
            ShipAddress = raw.ShipAddress,
            ShipCity = raw.ShipCity,
            ShipRegion = raw.ShipRegion,
            ShipPostalCode = raw.ShipPostalCode,
            ShipCountry = raw.ShipCountry,
            OrderDetails = detailsByOrderId.TryGetValue(raw.EntityId, out var details) ? details : new List<OrderDetail>()
        }).ToList();

        // Step 5: Pre-serialize for deserialization benchmarks
        _jsonString = System.Text.Json.JsonSerializer.Serialize(_orders, StjOptions);
        _messagePackBytes = MessagePackSerializer.Serialize(_orders);

        using var ms = new MemoryStream();
        Serializer.Serialize(ms, _orders);
        _protobufBytes = ms.ToArray();

        Console.WriteLine($"Loaded {_orders.Count} orders with {_orders.Sum(o => o.OrderDetails.Count)} order details.");
        Console.WriteLine($"JSON size: {_jsonString.Length:N0} chars");
        Console.WriteLine($"MessagePack size: {_messagePackBytes.Length:N0} bytes");
        Console.WriteLine($"Protobuf size: {_protobufBytes.Length:N0} bytes");
    }

    #region System.Text.Json Benchmarks

    [Benchmark(Description = "System.Text.Json Serialize")]
    public string SystemTextJson_Serialize()
    {
        return System.Text.Json.JsonSerializer.Serialize(_orders, StjOptions);
    }

    [Benchmark(Description = "System.Text.Json Deserialize")]
    public List<Order>? SystemTextJson_Deserialize()
    {
        return System.Text.Json.JsonSerializer.Deserialize<List<Order>>(_jsonString, StjOptions);
    }

    #endregion

    #region Newtonsoft.Json Benchmarks

    [Benchmark(Description = "Newtonsoft.Json Serialize")]
    public string NewtonsoftJson_Serialize()
    {
        return JsonConvert.SerializeObject(_orders, NewtonsoftSettings);
    }

    [Benchmark(Description = "Newtonsoft.Json Deserialize")]
    public List<Order>? NewtonsoftJson_Deserialize()
    {
        return JsonConvert.DeserializeObject<List<Order>>(_jsonString, NewtonsoftSettings);
    }

    #endregion

    #region MessagePack Benchmarks

    [Benchmark(Description = "MessagePack Serialize")]
    public byte[] MessagePack_Serialize()
    {
        return MessagePackSerializer.Serialize(_orders);
    }

    [Benchmark(Description = "MessagePack Deserialize")]
    public List<Order>? MessagePack_Deserialize()
    {
        return MessagePackSerializer.Deserialize<List<Order>>(_messagePackBytes);
    }

    #endregion

    #region Protobuf Benchmarks

    [Benchmark(Description = "protobuf-net Serialize")]
    public byte[] Protobuf_Serialize()
    {
        using var ms = new MemoryStream();
        Serializer.Serialize(ms, _orders);
        return ms.ToArray();
    }

    [Benchmark(Description = "protobuf-net Deserialize")]
    public List<Order>? Protobuf_Deserialize()
    {
        using var ms = new MemoryStream(_protobufBytes);
        return Serializer.Deserialize<List<Order>>(ms);
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Finds the JSON file by searching multiple possible locations.
    /// </summary>
    private static string FindOrdersJson()
    {
        var fileName = JsonFileName;
        var projectDir = @"C:\Users\Owner\Documents\BLG374E-Project";
        
        var candidates = new List<string>
        {
            // Project directory (most reliable)
            Path.Combine(projectDir, fileName),
            // Current directory
            fileName,
            Path.Combine(Directory.GetCurrentDirectory(), fileName),
        };

        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                return Path.GetFullPath(path);
            }
        }

        throw new FileNotFoundException($"Could not find {fileName}");
    }

    #endregion
}

#endregion

#region Entry Point

public class Program
{
    public static void Main(string[] args)
    {
        // Parse command line: dotnet run -c Release -- orders_10x.json
        if (args.Length > 0)
        {
            SerializationBenchmarks.JsonFileName = args[0];
        }

        Console.WriteLine("==============================================");
        Console.WriteLine("  The Serial Latency-Killer");
        Console.WriteLine("  Project by Ata Türköz (150180011)");
        Console.WriteLine("==============================================");
        Console.WriteLine();
        Console.WriteLine($"Data file: {SerializationBenchmarks.JsonFileName}");
        Console.WriteLine("Benchmarking: System.Text.Json vs Newtonsoft.Json vs MessagePack vs protobuf-net");
        Console.WriteLine();

        // Create artifacts folder based on dataset name (e.g., results_orders_8x)
        var datasetName = Path.GetFileNameWithoutExtension(SerializationBenchmarks.JsonFileName);
        var artifactsPath = Path.Combine(Directory.GetCurrentDirectory(), $"results_{datasetName}");

        // Use InProcess toolchain to avoid file path issues with isolated benchmark processes
        var config = ManualConfig.Create(DefaultConfig.Instance)
            .AddJob(Job.Default.WithToolchain(InProcessEmitToolchain.Instance))
            .AddExporter(MarkdownExporter.GitHub)  // Outputs .md file
            .AddExporter(CsvExporter.Default)      // Outputs .csv file
            .WithArtifactsPath(artifactsPath);

        var summary = BenchmarkRunner.Run<SerializationBenchmarks>(config);
        
        Console.WriteLine($"\nResults exported to: {summary.ResultsDirectoryPath}");
    }
}

#endregion
