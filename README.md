# Application Capability Specification

**Working draft · not ratified · December 2026**

Anything here can change, including names and file formats. There are no releases or compatibility guarantees.

A package author can describe a task such as “persist workflow history”. An application developer selects it and can see the exact features it enables. An operator binds the resulting consumers to an approved connection in each environment. The developer can leave native settings untouched throughout.

Start with the [worked PostgreSQL journey](spec/journey.md). It follows one artifact from selection to deployment review and shows what happens when a binding breaks. The [draft specification](spec/draft.md) defines the behavior a portable planner should reproduce. The [contribution ownership proposal](decisions/contribution-ownership.md) compares three ways to define the primitive below an application capability. [Design decisions](decisions/README.md) explain the boundaries and outstanding questions. [Contributing](CONTRIBUTING.md) assigns the review and experiment work.

The [platform boundary and dependency diagram](decisions/platform-boundary.md) trace an independently hosted application, its optional CShells feature and its Elsa workflow adapter.

This repository defines a language-independent application contract. [Keelchart](https://github.com/valence-works/keelchart) implements an experimental subset of it and holds the conformance tests for that implementation. The decision records link to earlier experiments. Package acquisition, host activation, secret delivery and presentation have their own owners. Consumers can adopt the contract independently. The [4 December checkpoint](reviews/2026-12-04-private-checkpoint.md) and [reader brief](reviews/2026-12-04-reader-brief.md) are historical records from before this repository was public. No independent consumer has reviewed the draft yet.

## License

[MIT](LICENSE)
