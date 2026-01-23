# Simple script to multiply orders.json data with unique IDs
# Usage: python multiply_data.py 10x

import json
import sys
import copy

if len(sys.argv) != 2 or not sys.argv[1].endswith('x'):
    print("Usage: python multiply_data.py 10x")
    sys.exit(1)

multiplier = int(sys.argv[1][:-1])

with open('orders.json', 'r', encoding='utf-8') as f:
    data = json.load(f)

original_orders = data['SalesOrder']
original_details = data['OrderDetail']

new_orders = []
new_details = []

for i in range(multiplier):
    offset = i * 1000000  # Each copy gets IDs offset by 1M
    
    for order in original_orders:
        o = copy.copy(order)
        o['entityId'] = order['entityId'] + offset
        new_orders.append(o)
    
    for detail in original_details:
        d = copy.copy(detail)
        d['entityId'] = detail['entityId'] + offset
        d['orderId'] = detail['orderId'] + offset
        new_details.append(d)

data['SalesOrder'] = new_orders
data['OrderDetail'] = new_details

output_file = f'orders_{multiplier}x.json'
with open(output_file, 'w', encoding='utf-8') as f:
    json.dump(data, f, separators=(',', ':'))

print(f"Created {output_file}")
print(f"  Orders: {len(original_orders)} -> {len(new_orders)}")
print(f"  Details: {len(original_details)} -> {len(new_details)}")
