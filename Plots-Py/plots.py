import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns
import glob
import re
import os

# ==========================================
# CONFIGURATION
# ==========================================
# 1. Place all your BenchmarkDotNet CSVs in the same folder as this script.
# 2. NAME YOUR FILES appropriately so the script knows the scale.
#    Examples: "results-1x.csv", "bench-2x.csv", "report_32x.csv"
FILE_PATTERN = "*.csv" 

# ==========================================
# PART 1: AUTOMATED DATA INGESTION
# ==========================================

def clean_time_to_ms(value_str):
    """Converts '1,234.5 us', '500 ns', '1.2 ms' to milliseconds (float)"""
    if not isinstance(value_str, str): return value_str
    clean_val = value_str.replace(',', '')
    val_num = float(re.sub(r'[^\d\.]', '', clean_val))
    
    if 'ns' in value_str: return val_num / 1_000_000
    if 'us' in value_str or 'μs' in value_str: return val_num / 1_000
    if 'ms' in value_str: return val_num
    if 's' in value_str:  return val_num * 1000
    return val_num

def extract_scale_from_filename(filename):
    """Finds '1x', '2x', '32x' in the filename. Defaults to 1x if not found."""
    match = re.search(r'(\d+)x', filename, re.IGNORECASE)
    if match:
        return int(match.group(1))
    return 1 # Default

# Get list of all CSV files
all_files = glob.glob(FILE_PATTERN)
master_df = pd.DataFrame()

print(f"Found {len(all_files)} CSV files: {[os.path.basename(f) for f in all_files]}")

for filename in all_files:
    try:
        # Read the file
        df = pd.read_csv(filename)
        
        # 1. Extract Scale
        scale_factor = extract_scale_from_filename(filename)
        df['Scale'] = scale_factor
        
        # 2. Clean Data
        df['Time_ms'] = df['Mean'].apply(clean_time_to_ms)
        
        # 3. Clean Library Name (Remove 'Serialize', extra quotes)
        # Assuming column 'Method' exists
        if 'Method' in df.columns:
            df['Library'] = df['Method'].astype(str).str.replace("'", "") \
                                        .str.replace(" Serialize", "") \
                                        .str.replace(" Deserialize", "")
            
            # Filter for Serialization only (optional, remove if you want both)
            df = df[df['Method'].astype(str).str.contains('Serialize')]
            
            # Append to master list
            master_df = pd.concat([master_df, df[['Library', 'Scale', 'Time_ms']]])
            
    except Exception as e:
        print(f"Skipping {filename}: {e}")

if master_df.empty:
    print("Error: No valid data found. Make sure your CSVs have 'Method' and 'Mean' columns.")
    exit()

# Sort by Scale and Library for clean plotting
master_df = master_df.sort_values(by=['Scale', 'Library'])

# ==========================================
# PART 2: GENERATE THE SCALING GRAPH
# ==========================================
sns.set_style("whitegrid")
plt.figure(figsize=(12, 7))

# Create the Line Chart
sns.lineplot(
    data=master_df, 
    x='Scale', 
    y='Time_ms', 
    hue='Library', 
    style='Library',
    markers=True, 
    dashes=False,
    linewidth=2.5,
    palette='deep' # 'deep', 'bright', 'viridis'
)

# Formatting
plt.title('Serialization Performance Scaling (1x - 32x)', fontsize=16, fontweight='bold')
plt.xlabel('Data Scale Factor (1x = ~34k records)', fontsize=12)
plt.ylabel('Mean Execution Time (ms)', fontsize=12)

# Force X-Axis to show only the scales found in the files
unique_scales = sorted(master_df['Scale'].unique())
plt.xticks(unique_scales)

# Add grid and save
plt.grid(True, which='major', linestyle='--', linewidth=0.7)
plt.tight_layout()
plt.savefig('Benchmark_Scaling_Automated.png', dpi=300)

print("Success! Graph saved as 'Benchmark_Scaling_Automated.png'")
plt.show()