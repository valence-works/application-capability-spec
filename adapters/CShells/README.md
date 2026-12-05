# CShells named-reference adapter

Private preview candidate for CShells 0.0.31 and .NET 10. The ACS specification lead owns this adapter and its CShells fixture for this iteration. Reference Implementation owns the core package, binding semantics and reference CLI. The conformance corpus, recorded transcripts and CShells runtime are separate upstream inputs. [Preview SDK decision](https://github.com/valence-works/application-capability-spec/pull/10)

The host calls `NamedReferenceProjection.Prepare` from its existing `IShellSettingsPreparer`. It passes the final native composition, the reviewed scope, selected slot-to-feature mappings, authorized resource facts, and its map of connection IDs to nonsecret native reference names. The portable resolver evaluates each slot. The adapter maps each successful decision to one direct scalar feature property and returns either a complete patch or diagnostics. The host refuses the candidate if the patch is absent. Empty enrollment yields an empty patch. DI registration, effective resource scope, reference delivery and runtime verification belong to the host.

Use exact feature identities and a map for the current host/package revision. Dependency-added features appear in the same observed composition. Unknown requested features leave the enrolled candidate unverified. A missing mapped feature, opaque native configurator, conflicting authored value, repeated slot or target, or absent native reference name prevents the patch. An existing authored null remains a conflict. All emitted values are nonempty reference names. Arbitrary JSON settings, nested option binding, external authorization, root configuration fallback and secret retrieval are outside this preview slice. A target with other configuration sources must reconcile their precedence before it claims the projected value will take effect.

## Private installation and acceptance

From the adapter worktree, use a disposable directory for the package source and caches. The commands assume zsh or bash, Git and the .NET 10 SDK.

```sh
trial_dir=$(mktemp -d)
mkdir -p "$trial_dir/core-src" "$trial_dir/feed"
git fetch origin incubation/core-preview-package
git archive edf054b9aa327b612d369475e97977c6bad9aa26 reference/BindingPolicy | tar -x -C "$trial_dir/core-src"
dotnet pack "$trial_dir/core-src/reference/BindingPolicy/ApplicationCapabilities.Core.csproj" -o "$trial_dir/feed" --source https://api.nuget.org/v3/index.json

adapter=adapters/CShells/ApplicationCapabilities.Adapters.CShells.csproj
host=experiments/cshells-host/Host.csproj
fixture=conformance/revoked-explicit/revoked-binding.json
dotnet restore "$adapter" --packages "$trial_dir/adapter-cache" --source "$trial_dir/feed" --source https://api.nuget.org/v3/index.json
dotnet pack --no-restore "$adapter" -o "$trial_dir/feed"
dotnet restore "$host" --packages "$trial_dir/host-cache" --source "$trial_dir/feed" --source https://api.nuget.org/v3/index.json
dotnet build --no-restore "$host"
dotnet run --no-build --project "$host" -- --projection-checks
dotnet run --no-build --project "$host" -- "$fixture" > "$trial_dir/baseline.jsonl"
cmp "$trial_dir/baseline.jsonl" experiments/cshells-host/observed.jsonl
dotnet run --no-build --project "$host" -- "$fixture" experiments/cshells-host/read-only-telemetry.json > "$trial_dir/role.jsonl"
cmp "$trial_dir/role.jsonl" experiments/cshells-host/read-only-observed.jsonl
```

On 5 December 2026 both transcripts matched the unmodified PR #7 oracles. The disposable host saw an implicit recording feature, resolved a named binding, retained active generation 1 after refusal with zero new registrations, then activated generation 3 after deliberate reset. The projection checks separately exercised native reference-name translation, unknown closure, exact feature identity, configurator precedence, duplicate or conflicting targets, missing references and empty enrollment. The product-specific mappings and authority were fixture inputs. The packages stayed in a local folder. Independent adapter review and real product runtime evidence remain open.
