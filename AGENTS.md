# Working on Coinbase.Net

For library development, use this file. For code that consumes the library, read the [Coinbase.Net skill](.claude/skills/coinbase-net/SKILL.md). [llms.txt](llms.txt) indexes the remaining documentation.

## Repository layout

- [Client interfaces](Coinbase.Net/Interfaces/Clients/): public endpoint signatures and XML documentation.
- [Clients](Coinbase.Net/Clients/): REST, WebSocket, and Shared API implementations, grouped by API and transport.
- [Models](Coinbase.Net/Objects/Models/), [options](Coinbase.Net/Objects/Options/), and [enums](Coinbase.Net/Enums/): wire models and configuration.
- [Unit tests](Coinbase.Net.UnitTests/): request/response fixtures, subscription validation, and example compilation.
- [AI-friendly examples](Examples/ai-friendly/): complete consumer programs.

## Coinbase API routing

- Use `AdvancedTradeApi` for spot, US derivatives, and Coinbase App portfolio funding. Use `GlobalDerivativesApi` for the derivatives gateway on both REST and WebSocket clients.
- When documenting gateway methods, verify the signatures in the [Global Derivatives interfaces](Coinbase.Net/Interfaces/Clients/GlobalDerivativesApi/) and keep the [routing reference](.claude/skills/coinbase-net/references/api-surfaces.md) and [gateway example](Examples/ai-friendly/06-global-derivatives.cs) in sync.

## Build and validation

Run commands from the repository root. Use the SDK configured in the [build workflow](.github/workflows/dotnet.yml); targets and dependencies are defined in the [library project](Coinbase.Net/Coinbase.Net.csproj).

```sh
dotnet restore Coinbase.Net.sln
dotnet build Coinbase.Net.sln --no-restore
dotnet test Coinbase.Net.UnitTests/Coinbase.Net.UnitTests.csproj --no-build --filter "FullyQualifiedName!~IntegrationTests"
```

Debug builds select a subset of frameworks. To check every supported target:

```sh
dotnet build Coinbase.Net/Coinbase.Net.csproj -p:BuildAllFrameworks=true
```

Run focused tests for the change. For edits to consumer examples:

```sh
dotnet test Coinbase.Net.UnitTests/Coinbase.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```

That test compiles the examples; it does not execute their exchange operations or validate Markdown snippets. The normal test command above excludes integration fixtures. Native REST and socket integration fixtures have `Run = false`; Shared REST integration can be enabled with `INTEGRATION=1`. Inspect integration fixtures before running the unfiltered CI test command; they can contact the exchange. Do not enable authenticated exchange calls as part of routine validation.

## Implementation conventions

- Use the matching client interface and a neighboring endpoint implementation as the starting point. Preserve endpoint metadata, serialization, signing, rate limits, and cancellation behavior.
- Update public interfaces and XML documentation together with implementations. Add meaningful request/response or subscription coverage when behavior changes.
- Keep Shared API adapters consistent with native endpoint behavior; verify capability support and trading modes against the implemented surface.
- Preserve serialization compatibility and source-generated JSON metadata when changing models.
- Keep changes compatible with every target in the library project; gate framework-specific APIs where required.

## AI documentation ownership

- [SKILL.md](.claude/skills/coinbase-net/SKILL.md) owns consumer conventions and routes to detailed skill references.
- [API surfaces](.claude/skills/coinbase-net/references/api-surfaces.md) owns endpoint routing; [usage](.claude/skills/coinbase-net/references/usage.md) owns snippets.
- Link to those files instead of repeating API guides here or in tool-specific instructions.
- Keep skill links relative. References outside the skill are checkout-only; packaged guidance must remain usable without repository sources.
- The project packs [.claude/skills](.claude/skills/) into `skills/` in NuGet. After changing its layout, inspect package entries and verify referenced resources are included.
