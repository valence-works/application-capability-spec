# Independent native path: standalone SQLite host

A private technical control for the [preview SDK gate](https://github.com/valence-works/application-capability-spec/pull/10). This is a native host implementation separate from CShells; it references the installed, unchanged ACS core package and has no CShells adapter dependency. It is reference-owned incubation evidence, **not** evidence of adoption by an independent product team. The [independent Python implementation](https://github.com/valence-works/application-capability-spec/pull/2) remains the independently authored conformance oracle; this executable does not replace it.

The native host owns three distinct identifiers: `file-orders`, `file-audit-log`, `file-audit-trace`. In each fresh process it reads the reviewed authored bindings and the simulated local authority facts, calls the same installed resolver for all supplied slots, and applies the native SQLite store mapping only if the candidate resolves completely. The CLI returns exit 2 with the candidate explanation on a blocked review. The persisted active snapshot and database rows remain unchanged. Deliberate reset removes the two explicit keys and activates a subsequent snapshot. It writes one record per sink by invoking the installed SQLite CLI. The old telemetry records are retained and new records go to primary; no data migration.

## Reproduce

Pack the core to a private local directory as documented in [the core README](../README.md), using [PR #12](https://github.com/valence-works/application-capability-spec/pull/12). Restore in a clean checkout containing this host's files and without referencing the core project or the adapter. Requires a .NET SDK capable of targeting net8.0, actual .NET 8 runtime, SQLite CLI on PATH, and Python 3 with SQLite support (checker only).

```sh
dotnet restore reference/NonCShellsHost/NonCShellsHost.csproj --source "$scratch/feed" --source https://api.nuget.org/v3/index.json --disable-parallel
python3 reference/verify_local_package.py "$scratch/feed/ApplicationCapabilities.Core.0.1.0-preview.1.nupkg" reference/NonCShellsHost/obj/project.assets.json net8.0
dotnet build reference/NonCShellsHost/NonCShellsHost.csproj --no-restore -p:UseSharedCompilation=false -p:BuildInParallel=false
python3 reference/NonCShellsHost/check_host.py "$dotnet8" reference/NonCShellsHost/bin/Debug/net8.0/NonCShellsHost.dll "$baselineFixture" "$roleOverlay"
```

Use the exact [experiment baseline](https://github.com/valence-works/application-capability-spec/blob/94d99bb5bc77093de60434e5143c1d32d175443a/conformance/revoked-explicit/revoked-binding.json) (Git blob `dd1de868fa5e9e543a46ed790530236d211ce309`) and [role overlay](https://github.com/valence-works/application-capability-spec/blob/64e2436588064884a9702e9ceb3787865c637c5b/experiments/cshells-host/read-only-telemetry.json) (blob `87e5363e76c39e15499fef43a76ef0767a261581`). The checker is a development-only runner and checks the unchanged expectations independently of the host's candidate resolution.

## Observed private receipt, 2026-12-05

Exact host code `ed946c5f7cbf8eac3414ae2f85d86481bc24d6b9`, SDK 10.0.404, native .NET 8.0.34 from verified isolated runtime, macOS arm64, SQLite CLI 3.54.0. The clean restored graph had exactly one package library and selected the net8.0 asset. The restore SHA-512 matched the earlier #12 local nupkg (SHA-256 `4af791bee6a361c33c8c61964a2ac61dab6e797ce8206283fa9c6bf110914570`). Zero build warnings/errors. The final checker completed with exit zero:

```text
PASS baseline/review generation=1 writes=3 decisions=['primary/default', 'telemetry/explicit', 'telemetry/explicit']
PASS baseline/revoke generation=1 writes=0 decisions=['primary/default', 'revoked/explicit', 'revoked/explicit']
PASS baseline/reset generation=2 writes=3 decisions=['primary/default', 'primary/default', 'primary/default']
PASS role/review generation=1 writes=3 decisions=['primary/default', 'telemetry/explicit', 'telemetry/explicit']
PASS role/restrict-role generation=1 writes=0 decisions=['primary/default', 'incompatible/explicit', 'incompatible/explicit']
PASS role/reset generation=2 writes=3 decisions=['primary/default', 'primary/default', 'primary/default']
6 fresh host process observations; 18 slot checks; immutable artifact 43cfc04abb0b54d3dfb73642128e811f0a65560d183cee02c00e8921aae31cd4
```

The checker opened the SQLite files read-only after each invocation and verified exact sink, handle, generation and artifact digest for every row. The initial primary and telemetry stores contained 1 and 2 rows respectively. During refusal both remained unchanged, the persisted active generation stayed 1, and authored assignments stayed explicit. The original review receipt remained byte-identical. After reset, the old telemetry still held two records; primary held four (one generation-1 and three generation-2). Role restriction retained telemetry's supplied availability and reference availability but changed its granted role from rw to ro; reset did not restore that role. The persisted settings including explicit false, zero, and opaque extension stayed unchanged.

The same four frozen application files were verified on all six invocations:

| File | SHA-256 |
| --- | --- |
| NonCShellsHost.dll | `eca1246a0a3e0a33866d66ea1afe1086f0d2a8e59c1eda423ebc2b0bdeb4b129` |
| ApplicationCapabilities.Core.dll | `c71ab5e12470ffb296a7069e4fddc5eb46b469a4851164ea199cf907387e4595` |
| NonCShellsHost.deps.json | `15995787db884a9ebdbc5ddf5bb1923f56cec716d590bc923c18280b4c8d97ef` |
| NonCShellsHost.runtimeconfig.json | `088bcc1a867d80d3923a812855f7ae9297fc8ac3d844cf9a83510bd8d1352af8` |

The checker deletes the two disposable state directories when finished. The native runtime and SQLite CLI are recorded environment dependencies, not part of the four-file digest. This host's state writes are serialized by the fixture runner, not crash-atomic transactions; it does not claim a production-grade deployment mechanism, native dependency closure, database migration, externally enforced access or revocation, secret retrieval, broad compatibility or owner-confirmed product adoption. No package publication.

## Private SDK milestone cross-check

This reference workstream consumes the existing owners' receipts, without substituting the new local host for product evidence.

| Acceptance criterion | Pinned evidence | Boundary |
| --- | --- | --- |
| Pure core installed, verified on native .NET 8/10 | [#12](https://github.com/valence-works/application-capability-spec/pull/12), head `a49e0a28c09112b83b28ea35f6c91875e5afe970` | 40 assertions per runtime; zero package dependencies. |
| Optional native adapter installed and reviewed | [Architecture/adapter receipt](https://github.com/valence-works/application-capability-spec/blob/535ce8c30cdcf355d302b4f2fe73dd2eb7431cde/decisions/preview-sdk.md#compatible-source-and-archive-receipt--5-december), [#11](https://github.com/valence-works/application-capability-spec/pull/11) `03860f161751e292efb9a5649ec1843927f7918f` | Reviewed adapter source `738b041c2dda49125dba842f9ba68d7c7611a8fe`; separate archive hash per scratch build. Native omission detection remains a host responsibility. |
| Independent oracle | [#2](https://github.com/valence-works/application-capability-spec/pull/2), `9330ed6990f65b62cf8a174b93cf84b30a737b8e` | Python worker and its SQLite observations are independently authored; the new checker preserves the unchanged shared expectations. |
| Second installed-core native path | This host, tested code `ed946c5f7cbf8eac3414ae2f85d86481bc24d6b9` | Real SQLite rows and six fresh processes. Not an independent product owner adoption. |
| Custom Packboat Essentials Development receipt | [Product-owned receipt and independent QA](https://github.com/valence-works/packboat/issues/55#issuecomment-7435582163), accepted manifest `sha256:78cce14b60913142e613985a5e17a247830f6f5438cee9f7921b9aaad525944f`, runtime receipt SHA-256 `e6902554744f88bf007c631f5e0e9adade2f7c7181478af59effee2a01f6f10d` | The product owner and QA record Completed Write Line and Evaluate Decision (500 → Automatic) on that exact manifest. This supersedes the earlier nonterminal dispatch receipt, not the separate ACS enrollment/connection-provenance gate, Packboat placement qualification or staging UX acceptance. The observed assembly-resolution log category is unclassified outside the two workflows. |

The specification lead owns reconciliation into the normative plan and product owners retain adoption authority. The [handoff discussion](https://github.com/valence-works/application-capability-spec/pull/10#issuecomment-7443236603) requests independent review of this technical path and an independently maintained host-owner confirmation before considering native CShells adoption. Distribution and stable API decisions remain separate.

### Architecture follow-up: independent aggregate digest

Architecture gave GO for the bounded private trial at `6dc83b9` and requested independent recomputation of the combined artifact digest. Checker commit `2e33fbc2244d27d681716d15dfe0576df0803318` now requires exactly the four application filenames, recomputes their SHA-256 values from actual bytes, serializes the sorted name/hash pairs using the documented host JSON representation, and independently asserts the aggregate SHA-256 against each receipt.

Re-ran the strengthened checker with the **unchanged** four compiled files above, using the prior isolated .NET 8 host, no rebuild. All six observations and 18 slot checks passed; the verified aggregate remained `43cfc04abb0b54d3dfb73642128e811f0a65560d183cee02c00e8921aae31cd4`. A disposable negative-control runner changed only the supplied aggregate to 64 zeros while leaving the real artifact and individual file hashes intact. The checker rejected that receipt with exit 1 and diagnostic `Combined application artifact digest does not identify the verified files`. No change to host executable, package, original baseline or role overlay.
