# Contributing

You need the .NET 10 SDK installed.

## Good to know

- **Merging to `main` publishes.** Every push to `main` that changes `src/BlissfulResults` or `version.json` releases a new package
  to nuget.org, once the tests have passed.
- **The version is computed** from `version.json` and the git history. Only edit `version.json` to raise the major or minor version.
- **Warnings are errors**, including missing XML documentation on public members.
- **No dependencies.** The library only uses the .NET base libraries, and a test enforces it.
- **Nothing throws**, except on `null` arguments. An api that can throw belongs in `BlissfulResults.CanThrow`.

## Adding or changing an extension

- Provide the synchronous and asynchronous overloads, for the result as well as for a `Task` of it.
- Cover every overload in `tests/BlissfulResults.Tests/Laws`. A test fails if you miss one.
- Describe it in [docs/extensions.md](docs/extensions.md).

## Benchmarks

Run them from their own folder, because the update script looks for the results there:

```bash
cd tests/BlissfulResults.Benchmarks
dotnet run -c Release -- --filter '*'
```

A full run takes about 20 minutes. Close other programs to get reliable numbers. While developing, run only what you need, for
example `--filter '*BindBenchmarks*'`.

### Updating the README

The benchmark tables in the README are generated. After a full run, go back to the repository root and run:

```bash
dotnet run scripts/update-benchmarks.cs
```

The script refuses partial runs. Do not edit the text between the `benchmarks` markers by hand.
