# Working on Aster.Net

For library development, use this file. For code that consumes the library, read the [Aster.Net skill](.claude/skills/aster-net/SKILL.md). [llms.txt](llms.txt) indexes the remaining documentation.

## Repository layout

- [Client interfaces](Aster.Net/Interfaces/Clients/) — public endpoint signatures and XML documentation.
- [Clients](Aster.Net/Clients/) — REST, WebSocket, and Shared API implementations, grouped by API and transport.
- [Models](Aster.Net/Objects/Models/), [options](Aster.Net/Objects/Options/), and [enums](Aster.Net/Enums/) — wire models and configuration.
- [Unit tests](Aster.Net.UnitTests/) — request/response fixtures, subscription validation, and example compilation.
- [AI-friendly examples](Examples/ai-friendly/) — complete consumer programs.

Use `SpotV3Api` and `FuturesV3Api` on both REST and WebSocket clients. Put REST methods in the matching `ExchangeData`, `Account`, or `Trading` interface and implementation. Check the actual route for each operation. Spot market data uses `/api/v3/` and futures market data uses `/fapi/v3/`. Add subscriptions to the corresponding socket API.

## Build and validation

Run commands from the repository root. Use the SDK configured in the [build workflow](.github/workflows/dotnet.yml). Targets and dependencies are defined in the [library project](Aster.Net/Aster.Net.csproj).

```sh
dotnet restore Aster.Net.sln
dotnet build Aster.Net.sln --no-restore
dotnet test Aster.Net.UnitTests/Aster.Net.UnitTests.csproj --no-build
```

Debug builds select a subset of frameworks. Run this command to check every supported target.

```sh
dotnet build Aster.Net/Aster.Net.csproj -p:BuildAllFrameworks=true
```

Run focused tests for the change. For edits to consumer examples, run the compilation test.

```sh
dotnet test Aster.Net.UnitTests/Aster.Net.UnitTests.csproj --filter FullyQualifiedName~AiExampleCompileTests
```

That test compiles the examples. It does not execute their exchange operations or validate Markdown snippets. Integration tests are disabled by default. Do not enable authenticated exchange calls as part of routine validation.

## Implementation conventions

- Use CRLF line endings.
- Use `IEnumerable<T>` for collection inputs and arrays (`T[]`) for collection outputs and model properties.
- Use the matching client interface and a neighboring endpoint implementation as the starting point. Preserve endpoint metadata, serialization, signing, rate limits, and cancellation behavior.
- Update public interfaces and XML documentation together with implementations. Add meaningful request/response or subscription coverage when behavior changes.
- Reuse the existing test structures. Extend [RestRequestTests](Aster.Net.UnitTests/RestRequestTests.cs) and its [endpoint fixtures](Aster.Net.UnitTests/Endpoints/) under `SpotV3` or `FuturesV3` and the matching REST topic. Extend [SocketSubscriptionTests](Aster.Net.UnitTests/SocketSubscriptionTests.cs) and its [subscription fixtures](Aster.Net.UnitTests/Subscriptions/) under `Spot` or `Futures` for WebSocket subscriptions.
- Use `SharedApi` (V2) for new adapters and preserve `SharedClient` (V1) compatibility. Match native endpoint behavior and verify capabilities and trading modes separately for spot and futures.
- Preserve serialization compatibility and update [AsterSourceGenerationContext](Aster.Net/Converters/AsterSourceGenerationContext.cs) when adding or changing serialized types.
- Keep changes compatible with every target in the library project. Gate framework-specific APIs where required.

## Naming

Use these terms for new public C# names. Preserve existing public signatures. Preserve Aster's exact field names and values in JSON mappings, requests, and XML documentation.

| Aster term | Library term |
| --- | --- |
| Market or Instrument | Symbol |
| Currency | Asset |
| Amount or Size (when Size denotes a quantity) | Quantity |
| Chain | Network |
| Execution or Fill | Trade |
| Commission | Fee |

## Enums

- Use an enum for a bounded set of strings or integers that represent categories or states.
- Use `string` for open-ended network names and preserve their exact casing. Keep the existing [NetworkType](Aster.Net/Enums/NetworkType.cs) mappings for bounded numeric chain IDs used by the Shared API.
- Annotate the enum with `[JsonConverter(typeof(EnumConverter<ENUMTYPE>))]`, replacing `ENUMTYPE` with the enum's name.
- Map each member with `[Map("STRINGORINTVALUE")]`. Quote integer codes too, for example `[Map("1")]`.
- Write each member's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`. Use the exact mapped value, including casing.

## Models

- Use `int` or `long` for whole numbers. Choose the type that covers the field's maximum range.
- Use `DateTime` for timestamps, including those encoded as integers.
- Use `decimal` for any numeric field that can have a fractional part, even when the API sends it as a JSON string.
- Use nullable annotations (`?`) for response properties that may be null, omitted, or empty. A count can usually be non-nullable because zero is a valid count. Use `decimal?` for `LastTradePrice` when no trade price is available, since zero would represent an actual price.
- Use `ArrayConverter<T>` when a JSON array represents a single C# object. Map each position with `[ArrayProperty(index)]`, as in [AsterKline](Aster.Net/Objects/Models/AsterKline.cs).
- Write each property's XML summary as `["<c>JSONVALUE</c>"] VALUEDESCRIPTION`, using the JSON field name for `JSONVALUE`.

## Endpoints

Keep API-wide serialization defaults in [AsterExchange](Aster.Net/AsterExchange.cs). Create parameters with `new Parameters(AsterExchange._parameterSerializationSettings)`. The defaults use numeric decimals, Unix milliseconds, repeated values for arrays, and no parameter sorting.

Pass typed values directly to `parameters.Add`. Specify an override only when the endpoint requires a different format. For example, [futures account methods](Aster.Net/Clients/FuturesV3Api/Rest/AsterRestClientFuturesV3ApiAccount.cs) use `parameters.Add("type", side, EnumSerialization.Number)` for the numeric margin adjustment side.

Keep V3 signing in [AsterV3AuthenticationProvider](Aster.Net/AsterV3AuthenticationProvider.cs). Preserve the distinction between signer requests and wallet-signed actions, including the `signaction` marker, nonce, and chain ID handling.

Make optional API parameters nullable and default them to `null`. End every endpoint signature with `CancellationToken ct = default` and forward `ct` to the underlying call.

Keep parameters in this order, skipping groups that do not apply.

1. Symbol or contract type, when explicitly accepted by the endpoint
2. Symbol
3. ID filters
4. Other value filters
5. Timestamp filters
6. Limit, offset, and other pagination filters
7. Cancellation token

Use `/// <inheritdoc />` on the concrete method. Document the REST interface method with the following template. Include one `<param>` per parameter in signature order, using the C# parameter name in `name` and the exact API field name in `<c>`.

```csharp
/// <summary>
/// ENDPOINT DESCRIPTION
/// <para>
/// Docs:<br />
/// <a href="ENDPOINTDOCUMENTATIONURL" /><br />
/// Endpoint:<br />
/// ENDPOINTMETHOD ENDPOINTPATH<br />
/// </para>
/// </summary>
/// <param name="symbol">["<c>JSONFIELDNAME</c>"] PARAMETERDESCRIPTION</param>
/// <param name="ct">Cancellation token</param>
```

For WebSocket subscriptions, document the stream pattern in the endpoint block, for example `&lt;symbol&gt;@aggTrade`. Document the callback, subscription cancellation token, and returned subscription. Follow the [spot socket interface](Aster.Net/Interfaces/Clients/SpotV3Api/IAsterSocketClientSpotApi.cs) for single-symbol and multiple-symbol overloads.

## AI documentation ownership

- [SKILL.md](.claude/skills/aster-net/SKILL.md) owns consumer conventions and routes to detailed skill references.
- [API surfaces](.claude/skills/aster-net/references/api-surfaces.md) owns endpoint routing. [Usage](.claude/skills/aster-net/references/usage.md) owns snippets.
- Link to those files instead of repeating API guides here or in tool-specific instructions.
- Keep skill links relative. References outside the skill are checkout-only. Packaged guidance must remain usable without repository sources.
- The project packs [.claude/skills](.claude/skills/) into `skills/` in NuGet. After changing its layout, inspect package entries and verify referenced resources are included.
