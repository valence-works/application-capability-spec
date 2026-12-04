# Application Capability Specification

**Incubation draft · private review · December 2026**

A package author can describe a task such as “persist workflow history”. An application developer selects it and can see the exact features it enables. An operator binds the resulting consumers to an approved connection in each environment. The developer can leave native settings untouched throughout.

Start with the [worked PostgreSQL journey](spec/journey.md). It follows one artifact from selection to deployment review and shows what happens when a binding breaks. The [draft specification](spec/draft.md) defines the behavior a portable planner should reproduce. The [contribution ownership proposal](decisions/contribution-ownership.md) compares three ways to define the primitive below an application capability. [Design decisions](decisions/README.md) explain the boundaries and outstanding questions. [Contributing](CONTRIBUTING.md) assigns the review and experiment work.

The [platform boundary and dependency diagram](decisions/platform-boundary.md) trace an independently hosted application, its optional CShells feature and its Elsa workflow adapter.

This repository defines a language-independent application contract. A shared reference implementation can compute plans for multiple products. Package acquisition, host activation, secret delivery and presentation have their own owners. Consumers can adopt the contract independently. The [incubation checkpoint](decisions/platform-boundary.md#incubation-checkpoint) records the binding behavior reproduced through the reference CLI and a real CShells host. One review-and-reset walkthrough is proposed before a private consumer review. No releases or compatibility guarantees have been issued.
