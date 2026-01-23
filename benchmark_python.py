# Project by Ata Türköz (150180011)
# Simple Python JSON Serialization Benchmark

import json
import time
from statistics import mean, stdev
from datetime import datetime

# Load data
with open('orders.json', 'r', encoding='utf-8') as f:
    data = json.load(f)

# Transform to nested structure
details_by_order = {}
for detail in data['OrderDetail']:
    oid = detail['orderId']
    if oid not in details_by_order:
        details_by_order[oid] = []
    details_by_order[oid].append(detail)

orders = []
for order in data['SalesOrder']:
    order_copy = dict(order)
    order_copy['orderDetails'] = details_by_order.get(order['entityId'], [])
    orders.append(order_copy)

json_str = json.dumps(orders)

print("Python JSON Benchmark")
print(f"Orders: {len(orders)}, JSON size: {len(json_str):,} bytes")

# Benchmark
serialize_times = []
deserialize_times = []

for _ in range(32):
    start = time.perf_counter_ns()
    json.dumps(orders)
    serialize_times.append((time.perf_counter_ns() - start) / 1000)
    
    start = time.perf_counter_ns()
    json.loads(json_str)
    deserialize_times.append((time.perf_counter_ns() - start) / 1000)

ser_mean, ser_std = mean(serialize_times), stdev(serialize_times)
des_mean, des_std = mean(deserialize_times), stdev(deserialize_times)

print(f"Serialize:   {ser_mean:.1f} ± {ser_std:.1f} μs")
print(f"Deserialize: {des_mean:.1f} ± {des_std:.1f} μs")

# Export to markdown
md = f"""# Python JSON Benchmark Results

**Project by Ata Türköz (150180011)**

Generated: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}

## Data
- Orders: {len(orders)}
- Order Details: {sum(len(o['orderDetails']) for o in orders)}
- JSON Size: {len(json_str):,} bytes

## Results

| Operation | Mean (μs) | StdDev (μs) |
|-----------|-----------|-------------|
| Serialize | {ser_mean:.1f} | {ser_std:.1f} |
| Deserialize | {des_mean:.1f} | {des_std:.1f} |

## Configuration
- Library: Python `json` (stdlib)
- Iterations: 32
"""

with open('python_benchmark.md', 'w', encoding='utf-8') as f:
    f.write(md)

print(f"\nResults exported to: python_benchmark.md")
