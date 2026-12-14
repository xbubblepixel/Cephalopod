# Project query reference

`HutongGames.PlayMaker.Editor.ProjectQueryHelper.Query(string requestJson)` and `Scan()` return JSON strings. The table shows the JSON inside the call. Replace sample paths and names with project values. In an ordinary C# string, escape each JSON quote as `\"`, as in the quick start.

## Request examples

| Request | JSON |
| --- | --- |
| Inventory in one scene | `{"operation":"summary","scopeAssetPath":"Assets/Scenes/Arena.unity"}` |
| Find an asset by name | `{"operation":"findAssets","text":"Health","limit":20}` |
| Locate an FSM in a scene | `{"operation":"findFsms","scopeAssetPath":"Assets/Scenes/Arena.unity","text":"Player"}` |
| Describe a located FSM | `{"operation":"describeFsm","fsmRecordPath":"0/1/0/0","detail":"graph","limit":50}` |
| Discover an action's full type | `{"operation":"findActions","text":"FloatAdd","limit":20}` |
| Count exact action occurrences | `{"operation":"findActions","actionType":"HutongGames.PlayMaker.Actions.FloatAdd","limit":1}` |
| Locate references to a global within a scene | `{"operation":"findUsages","targetAssetPath":"Assets/Globals/Health.asset","scopeAssetPath":"Assets/Scenes/Arena.unity"}` |
| Locate recorded scene errors | `{"operation":"findErrors","scopeAssetPath":"Assets/Scenes/Arena.unity","limit":20}` |

Use the exact `recordPath` from a current `findFsms` result in the description request. Add its `scopeAssetPath` when known. A full type or supported target path can go straight into its respective query.

## Request fields

- `operation` defaults to `summary`. All operations accept an optional exact, project-relative `scopeAssetPath` with forward slashes. Omit it to include the whole cache, including indexed unsaved scenes. A nonexistent scope yields zero matches for discovery queries. A missing or unsupported `targetAssetPath` fails a usage query.
- Only `findAssets`, `findFsms`, `findActions`, `findUsages` and `findErrors` accept `text`. It is a case-insensitive substring of `label`, `path`, `assetPath`, `objectPath` or `actionType`. To search diagnostic descriptions or property paths, filter the returned records yourself. For an exact action, use the full `actionType` from a matching occurrence.
- `fsmRecordPath` and `detail` belong to `describeFsm`. `actionType` belongs to `findActions`. `targetAssetPath` belongs to `findUsages`. Use the documented spelling of fields. Unity's JSON parser ignores unknown fields.
- `limit` defaults to 50 and accepts 1 through 200. `offset` starts at zero. `summary` requires zero offset and returns counts. Use smaller pages if the execution tool cuts off a JSON response, especially for action parameters.

## Read a result

- `schemaVersion` is 1. `databaseVersion` identifies the cache format. On success, queries return `Ok` with `source: CachedProjectDatabase`. A `Failed` report carries the reason in `errors`. `coverage` describes freshness.
- `summary` has `counts` entries with `recordType` and `count`. Its `total` includes grouping and diagnostic records. For discovery operations, `total` counts matching occurrences across all pages. `records` contains this page. `nextOffset` is -1 on the last page.
- Each occurrence includes `recordType`, `label`, `assetPath`, `assetGuid`, readable `path`, `objectPath`, `fsm`, `state`, `actionType` and `propertyPath` when available. Diagnostics add `description`. Empty fields indicate missing context. Unsaved scenes have no asset path or GUID. For FSM-level actions, `state` can name the FSM.
- `recordPath` identifies an occurrence by child indices in this cache. `hierarchyId` can be shared. `siblingIndex` is the index under the parent record. A single asset can be referenced by several properties on the same action. Global event occurrences distinguish `Used` and `SentBy` in `usageRole`. Local variables and events have no supported asset target.

## Read an FSM description

`fsm.identity` locates the FSM and its owner. `fsm.source` is `ResolvedFsmFromCachedRecord`, so unsaved changes to the resolved FSM may be visible. All detail levels include `fsmName`, `stateCount`, `regionCount`, `transitionCount`, `actionCount` and `startStates` with IDs and region IDs.

- `overview` returns counts and start states with zero elements. Top-level `total` is therefore zero even for a populated FSM.
- `graph` adds region, state and transition elements. Use `id` and `parentId` to reconstruct nesting, `startStateId` for region entry, and `eventName`, `eventType` and `targetId` for transitions. An empty `targetId` means the target is missing or outside the described FSM. Event-sending actions can dispatch dynamically.
- `actions` includes the graph and ordered state actions, with `actionType`, `enabled` and flat `parameters`. For actions on the FSM itself, use `findActions`. Page `fsm.elements` using the top-level `hasMore` and `nextOffset`. All element kinds share that page.
- Parameter names are field paths such as `_eventTarget._target`. A `variableRef` identifies a variable by name, `None`, or `Constant` with a separate `.constant` entry. Unity objects carry an asset path or name. The helper bounds complex expansion to two levels, 16 children, 32 top-level fields and 64 entries per action. Strings are capped at 256 characters. `truncated` flags some collection or object limits, and `unavailable` marks a read failure. Treat omissions as unknown.

## Refresh or diagnose an unavailable query

When the question needs a refresh, call `Scan()` separately. After `Scanned`, repeat the required query from offset zero.

```csharp
UnityEngine.Debug.Log(HutongGames.PlayMaker.Editor.ProjectQueryHelper.Scan());
```

The incremental scan may temporarily load scenes. Saved scene scanning covers `Assets/`, and dynamic references can still be absent.

The DLL distribution ships `ProjectQueryHelper` in `PlayMaker.Editor.dll` (assembly name `PlayMaker.Editor`). Older builds may lack the helper. If a tool reports a missing type or namespace, its compiler needs access to that DLL. Use its documented reference mechanism if available. A busy-editor diagnostic calls for waiting until Edit Mode is idle. A rejected execution or persistent reference error should be reported with the diagnostic.
