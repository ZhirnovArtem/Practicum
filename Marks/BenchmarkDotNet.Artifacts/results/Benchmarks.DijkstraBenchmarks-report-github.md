```

BenchmarkDotNet v0.14.0, Windows 10 (10.0.19045.6456/22H2/2022Update)
AMD Ryzen 5 6600H with Radeon Graphics, 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.402
  [Host]   : .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2
  ShortRun : .NET 10.0.13 (10.0.1326.50504), X64 RyuJIT AVX2

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method      | N    | Mean        | Error       | StdDev     | Gen0     | Gen1     | Gen2     | Allocated  |
|------------ |----- |------------:|------------:|-----------:|---------:|---------:|---------:|-----------:|
| **BuildGraph**  | **100**  |    **15.87 μs** |    **29.58 μs** |   **1.621 μs** |   **9.5215** |        **-** |        **-** |   **78.18 KB** |
| RunDijkstra | 100  |    20.05 μs |    25.45 μs |   1.395 μs |   0.1221 |        - |        - |    1.22 KB |
| **BuildGraph**  | **300**  |   **409.23 μs** |   **620.37 μs** |  **34.004 μs** | **199.2188** | **199.2188** | **199.2188** |  **703.25 KB** |
| RunDijkstra | 300  |   198.82 μs |   580.34 μs |  31.810 μs |   0.2441 |        - |        - |    3.56 KB |
| **BuildGraph**  | **1000** | **5,695.73 μs** | **4,406.94 μs** | **241.559 μs** | **968.7500** | **968.7500** | **968.7500** | **7812.87 KB** |
| RunDijkstra | 1000 | 4,958.64 μs | 9,703.38 μs | 531.875 μs |        - |        - |        - |   11.77 KB |
