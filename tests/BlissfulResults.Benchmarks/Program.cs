using BenchmarkDotNet.Running;

// Run in Release, e.g.:
//   dotnet run -c Release -f net10.0 -- --filter '*'
//   dotnet run -c Release -f net10.0 -- --filter '*Bind*' --runtimes net8.0 net10.0
BenchmarkSwitcher
    .FromAssembly(typeof(Program).Assembly)
    .Run(args);
