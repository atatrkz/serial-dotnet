import pandas as pd
import matplotlib.pyplot as plt
import seaborn as sns
import glob
import re
import os

# ==========================================
# CONFIGURATION
# ==========================================
FILE_PATTERN = "*.csv"  # Matches any CSV in the folder

# ==========================================
# PART 1: DATA INGESTION & CLEANING
# ==========================================

def clean_memory_to_kb(value_str):
    """Converts '1.5 MB', '500 KB', '1024 B' to Kilobytes (float)"""
    if not isinstance(value_str, str): return value_str
    
    # Remove commas
    clean_val = value_str.replace(',', '')
    # Extract numeric part
    val_num = float(re.sub(r'[^\d\.]', '', clean_val))
    
    # Convert to KB
    if 'MB' in value_str: return val_num * 1024
    if 'GB' in value_str: return val_num * 1024 * 1024
    if 'KB' in value_str: return val_num
    if 'B' in value_str:  return val_num / 1024
    
    return val_num # Default assumption

def extract_scale_from_filename(filename):
    """Finds '1x', '32x' in filename. Defaults to 1x."""
    match = re.search(r'(\d+)x', filename, re.IGNORECASE)
    if match:
        return int(match.group(1))
    return 1

# Find and Read Files
all_files = glob.glob(FILE_PATTERN)
master_df = pd.DataFrame()

print(f"Processing {len(all_files)} files for Memory Analysis...")

for filename in all_files:
    try:
        df = pd.read_csv(filename)
        
        # 1. Get Scale & Clean Memory
        df['Scale'] = extract_scale_from_filename(filename)
        df['Memory_KB'] = df['Allocated'].apply(clean_memory_to_kb)
        
        # 2. Clean Library Name
        if 'Method' in df.columns:
            df['Library'] = df['Method'].astype(str).str.replace("'", "") \
                                        .str.replace(" Serialize", "") \
                                        .str.replace(" Deserialize", "")
            
            # Filter for Serialization only
            df = df[df['Method'].astype(str).str.contains('Serialize')]
            
            # Add to master list
            master_df = pd.concat([master_df, df[['Library', 'Scale', 'Memory_KB']]])
            
    except Exception as e:
        print(f"Skipping {filename}: {e}")

if master_df.empty:
    print("Error: No data found. Check your CSVs.")
    exit()

master_df = master_df.sort_values(by=['Scale', 'Library'])

# ==========================================
# PART 2: PLOT MEMORY ALLOCATION
# ==========================================
sns.set_style("whitegrid")
plt.figure(figsize=(12, 7))

# Plot Line Chart
sns.lineplot(
    data=master_df, 
    x='Scale', 
    y='Memory_KB', 
    hue='Library', 
    style='Library',
    markers=True, 
    dashes=False,
    linewidth=2.5,
    palette='magma' # 'magma' is good for showing intensity/heat
)

# Formatting
plt.title('Memory Allocation Scaling (GC Pressure)', fontsize=16, fontweight='bold')
plt.xlabel('Data Scale Factor (1x = ~34k records)', fontsize=12)
plt.ylabel('Allocated Memory (KB)', fontsize=12)

# Ensure X-Axis shows integer scales
unique_scales = sorted(master_df['Scale'].unique())
plt.xticks(unique_scales)

# Start Y-axis at 0 to show true scale
plt.ylim(bottom=0)

# Add grid and save
plt.grid(True, which='major', linestyle='--', linewidth=0.7)
plt.tight_layout()
plt.savefig('Benchmark_Memory_Scaling.png', dpi=300)

print("Success! Graph saved as 'Benchmark_Memory_Scaling.png'")
plt.show()