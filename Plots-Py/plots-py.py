import matplotlib.pyplot as plt
import pandas as pd
import seaborn as sns

# ==========================================
# DATA CONFIGURATION
# ==========================================

# 1. Python Standard Library (Hardcoded from your input)
python_data = {
    'Library': ['Python (Standard json)', 'Python (Standard json)'],
    'Operation': ['Serialize', 'Deserialize'],
    'Mean_us': [4020.1, 4394.8],
    'StdDev_us': [472.9, 514.0]
}

# 2. .NET Standard Library (System.Text.Json) (Extracted from your input)
# Serialize: 1,171.7 us | Deserialize: 1,817.0 us
dotnet_data = {
    'Library': ['.NET (System.Text.Json)', '.NET (System.Text.Json)'],
    'Operation': ['Serialize', 'Deserialize'],
    'Mean_us': [1171.7, 1817.0],
    'StdDev_us': [6.62, 8.85]
}

# Combine into one DataFrame
df_py = pd.DataFrame(python_data)
df_net = pd.DataFrame(dotnet_data)
df_comparison = pd.concat([df_py, df_net], ignore_index=True)

# ==========================================
# PLOTTING
# ==========================================
sns.set_style("whitegrid")
plt.figure(figsize=(10, 6))

# Define custom colors: Python Blue vs .NET Purple
custom_palette = ['#3776ab', '#512bd4']

ax = sns.barplot(
    data=df_comparison,
    x='Operation',
    y='Mean_us',
    hue='Library',
    palette=custom_palette
)

# Formatting
plt.title('Cross-Language Baseline: Python vs .NET (Standard Libraries)', fontsize=15, fontweight='bold')
plt.ylabel('Mean Execution Time (μs) - Lower is Better', fontsize=12)
plt.xlabel('Operation', fontsize=12)

# Add Data Labels (Values on top of bars)
for container in ax.containers:
    ax.bar_label(container, fmt='%.0f μs', padding=3, fontsize=11, fontweight='bold')

plt.tight_layout()
plt.savefig('Benchmark_Python_vs_DotNet.png', dpi=300)

print("Success! Graph saved as 'Benchmark_Python_vs_DotNet.png'")
plt.show()