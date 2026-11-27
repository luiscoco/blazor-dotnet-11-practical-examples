param(
    [int]$ProcessId
)
dotnet tool install --tool-path ./.tools dotnet-counters
dotnet tool install --tool-path ./.tools dotnet-trace
& ./.tools/dotnet-counters monitor --process-id $ProcessId --counters System.Runtime,Microsoft.AspNetCore.Components
# In a second terminal: ./.tools/dotnet-trace collect --process-id PROCESS_ID --duration 00:00:30
