# Packboat trial · route a purchase approval with Evaluate Decision

**Private consumer trial, iteration 2.** An operator adds the ability to evaluate a published approval table inside an Elsa workflow. The observable result is an approval route derived from the environment’s input. Iteration 1 independently qualifies a stock Essentials Host/Studio image pair. The signed-in trial starts from that pair and goes through Packboat’s existing package discovery, Build Plan, review, publish and deployment paths.

[External trial declaration](application-capability.json) · [PM discovery scope](https://github.com/valence-works/packboat/issues/72) · [Architecture gate](https://github.com/valence-works/packboat/issues/79)

Packboat recorded the stock server candidate as `docker.io/elsaworkflows/elsa-essentials-host@sha256:652998012d4bc3031c919b15b992a384d2c9d5749bbf2e11e81c413f243f9158` (preview `4.0.0-preview.3221`, source `fefd8d8`). The add-on packages come from a different producer revision. The paired Studio digest, effective stock feature inventory and compatibility with these exact pins require qualification before custom composition. [Packboat #55 qualification record](https://github.com/valence-works/packboat/issues/55#issuecomment-7403969047)

## What the operator selects

Select one task and request two native features: `ActorDecisionsWorkflows` and `DecisionsEntityFrameworkCore`. The external declaration exposes the exact package identities, archive hashes and required native edges. Keep both the package-manifest feature ID and the CShells activation ID visible in technical review. The normal Nuplane resolution and CShells closure determine the actual image and enabled features.

| Package | Pinned version | Why it is present |
| --- | --- | --- |
| `Elsa.Decisions.Workflows.Actor` | 4.0.1-preview | Direct. Contributes Evaluate Decision and immutable decision material to workflow publication and execution. |
| `Elsa.Decisions.Api` | 4.0.6-preview | Direct. Supplies a required shell feature that the actor package’s NuSpec does not pull in. Provides the decision publication API. |
| `Elsa.Decisions` | 4.0.5-preview | Direct. Supplies the evaluator implementation required by the design feature. The design package references compiler/evaluator contracts. |
| `Elsa.Decisions.Persistence.EntityFrameworkCore` | 4.0.6-preview | Direct. Supplies the durable decision asset, version and test store used by this task. |
| `Elsa.Decisions.Design` | 4.0.6-preview | Resolved through the API package. Enables decision design and depends on the Decisions feature. |
| `Elsa.Decisions.Core` / `Elsa.Decisions.Persistence.Core` | 4.0.5-preview / 4.0.6-preview | Resolved contracts. No separate operator selection. |

Four direct add-on archives are the smallest set justified for this design with a durable store, assuming the stock host supplies the declared runtime prerequisites. The four serve distinct roles; package dependency ranges alone omit the evaluator and the Decisions API implementation. Optional Studio decision-authoring or tooling packages are outside the task. Publish the fixture table via the supported Decisions API. The workflow itself must execute the new activity. Jint is already in the curated profile and cannot establish this add-on delta. [Producer package list](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/docker/profiles/essentials-curated/packages.txt) · [Actor integration](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/extensions/Decisions/src/Workflows/Actor/README.md)

## Existing configuration and connections

Use the approved, writable, environment-local SQLite store from the Essentials trial. Review the default designation against the application, environment and shell. With the named `Elsa` store configured and that designation approved, leave `DecisionsEntityFrameworkCore:ConnectionName` absent. Keep the SQLite provider’s native default. The portable declaration declares a logical need; the deployment target provides actual values via its existing reviewed runtime mechanism. A native SQLite file fallback alone cannot establish the intended binding.

For the exception, review a disposable, separately prepared `DecisionsTrial` connection of the same provider for the Decisions consumer alone. Project its name through the native `DecisionsEntityFrameworkCore:ConnectionName` field. Reset removes that assignment and recomputes the approved default. Check the effective name through the runtime and applicable migration tooling. Keep the host’s other module connections and Actor Foundation execution store separate. Before switching a target, demonstrate the alternate has its own prepared schema and test data, or preview the proposed change and explicitly record that execution is unproven. Switching the binding never promises data movement. Missing named connections, conflicting inline values, absent projection or unsupported layouts stop deployment review. A specific named lookup that fails must never fall back silently. [Native EF connection rules](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/essentials/src/Persistence/EntityFramework/EfConnectionDefaults.cs) · [Decisions EF adapter](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/extensions/Decisions/src/Persistence/EntityFrameworkCore/README.md)

Initial authored settings are empty. On synthetic data only, enable the advanced `DecisionsDesign:RetainDetailedTestHistory` option in a disposable draft, review its diff, reset it to omission and freeze the original intent. Existing native default is false. Packboat’s metadata reader reports no evidenced displayed default for this legacy field. That difference belongs in the operator receipt. It is a concrete reason to keep the source of a default visible. [Native setting](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/extensions/Decisions/src/Design/DecisionsDesignFeature.cs)

## Evidence and entry-point limits

On 4 December 2026 the ACS reviewer downloaded the five published feature-bearing archives from the Elsa 4 Feedz source, inspected their NuSpecs and embedded `elsa-package.json` files, and verified their SHA-512 identities. They identify producer revision `5f45a3b`. An isolated .NET 10 project with the four direct pins restored 63 libraries, including the seven decision-domain packages above. Calling the unchanged Packboat `PackageFeatures.ReadAsync` source on the archives reproduced all five manifest IDs, native names and dependency lists. This was an archive-reader and NuGet restore check. The product’s resolved lock, with the chosen Essentials stock closure and platform, is still required. [Packboat metadata reader](https://github.com/valence-works/packboat/blob/0ed520fd6befac1e1ecfd3dd02a726cc3121c854/src/Portal/PackageFeatures.cs)

The published evaluator compiled the producer’s approval table and returned these three observed outputs. The executable decision content hash was `4d50ea39b9a201d5540a2ee094ced4bad90722290248ea879926e681ff238f70`. Use them as the oracle for workflow runs through the **custom** image. [Pinned approval table](https://github.com/elsa-workflows/elsa-foundation/blob/5f45a3b687874c9137742f8633c30649106824a8/specs/1195-business-decisions/evidence/interop/matrix/approval.dmn)

| Disposable environment | Workflow input (value) | Expected activity result |
| --- | ---: | --- |
| Development | 500 | Automatic |
| Staging | 2500 | Manager |
| Production | 12500 | Director |

## Handoff and completion

1. **PM** owns the operator journey and friction record. Start with “route a purchase approval.” Record where a reader had to guess a package, a dependency or the meaning of a connection. Keep only this task in iteration 2.
2. **Architecture** compares the iteration-1 server and Studio digests, package inventories, runtime versions and actual closure with this declaration. Verify all required feature IDs, especially `WorkflowsRuntimeKernelRetainedApi`, and that the stock host offers the workflow/decision publication entry points. Verify the existing target can project and reset a named Decisions connection. A Workbench qualification cannot substitute for the selected Essentials pair. If a compatible pin, package or projection is missing, record the exact discrepancy before changing package versions or the scope.
3. **Product engineering** runs the signed-in path, retains the reviewed manifest and immutable custom image digest, and promotes that digest through all three disposable environments. Publish the same decision material and workflow version, use the normal authorized test identity and capture deployment receipt, host/Studio digests, environment binding references and revision, health timestamp, completed instance ID and actual activity output. Recheck the earlier deployment after promotion. Respect each environment’s isolated storage and migration policy.
4. **ACS** compares declared selection, observed resolution and runtime evidence. Classify each discrepancy as missing declaration fact, misleading presentation, or unsupported host/target behavior. Only consumer evidence can reopen the corresponding specification decision. The signed-in workflow, target-specific bindings, image build and promotions remain unverified at this handoff.

The custom trial inherits the separate stock qualification and uses disposable targets. It introduces no new package resolver, hosting model, public release or Elsa GA work.
