# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Saft.Bg is an embeddable .NET library that **generates and validates Bulgarian SAF-T** (НАП — Standard
Audit File for Tax) documents against the official NRA XSD schema **V_1.0.2**. Target consumers are
ERP / accounting software vendors who must add SAF-T reporting for Bulgaria's 2026–2030 rollout.

This is an early-stage project (`0.1.0-alpha`) built incrementally, section-by-section, validator-driven.
Expect the builder to not yet cover every SAF-T document section — check `SaftDocumentBuilder.cs` and the
README status list for what's actually implemented before assuming a feature exists.

## Commands

```bash
dotnet build              # build both target frameworks (netstandard2.0, net8.0)
dotnet test                # run the xunit test suite (Saft.Bg.Tests, net8.0 only)
dotnet test --filter "FullyQualifiedName~ChartOfAccountsTests"   # run a single test class
dotnet test --filter "DisplayName~SomeTestMethod"                # run a single test method
dotnet pack src/Saft.Bg -c Release   # produce the multi-targeted NuGet package
```

There is no GitHub Actions workflow in this repo yet (`.github/` does not exist) despite a past commit
message mentioning CI — don't assume CI runs anywhere but locally.

## Architecture

Clean-architecture layering inside a single embeddable package (ports + implementations, SOLID),
all under `src/Saft.Bg/`:

```
Generated/    AuditFile and ~1198 other POCO types generated from the official NRA XSD (xscgen).
              This is the ground truth schema shape — read it to see exact element/type names,
              choices, and cardinality before writing mapping code against it.
Building/     Vendor-facing input model (SaftAccount, SaftCustomer, SaftInvoice, ...) + the
              ISaftDocumentBuilder / SaftDocumentBuilder that assembles a schema-valid AuditFile
              from that simple input. This is the primary public API surface for consumers.
Nomenclatures/ Embedded NRA reference data (chart-of-accounts taxonomy, invoice types, VAT tax
              types, payment methods) with lookup + validation (e.g. IsKnown(code)). This is the
              domain moat — the taxonomies aren't in the XSD itself.
Serialization/ ISaftReader / ISaftWriter ports; XmlSaftSerializer is the XmlSerializer-based
              implementation reading/writing AuditFile <-> XML.
Validation/   ISaftValidator port with two interchangeable strategies:
                - Xsd/XsdSaftValidator: structural schema validation against the official XSD.
                - BusinessRules/BusinessRulesSaftValidator: cross-field rules the XSD can't express
                  (double-entry balance per transaction, control-total reconciliation, entry counts).
              CompositeSaftValidator runs multiple strategies over the same document and merges
              results — adding a new validation strategy requires no change to existing ones.
```

**Key thing to know before touching the builder**: the BG SAF-T schema is very strict — most elements
are `minOccurs=1` even where empty values are allowed, and the `[Required]` annotations on the generated
types under-report this. **The XSD validator is the source of truth**, not the C# nullability/attributes.
A schema-valid Monthly file needs the full `Header` block *and* a populated `MasterFilesMonthly` (≥1
`Account`, `Customer`, `Supplier`, `TaxTableEntry`, `UOMTableEntry`, `Product`) plus GL entries. When
extending the builder, validate against the real XSD (`XsdSaftValidator`) rather than trusting the
generated model's attributes.

Several `xs:choice` groups appear in the generated schema (e.g. debit/credit balance pairs, Name vs
NameLatin, IBAN vs AccountNumber+SortCode bank accounts) — `SaftDocumentBuilder` picks one branch per
choice; check existing mapping methods (e.g. `MapAccount`, `MapCompany`) for the pattern before adding
a new one.

## Specification artifacts

The binding NRA spec lives under `spec/official-V_1.0.2/` (XSD, three official sample XML files,
structure definition spreadsheet, format/reporting PDF). See `spec/README.md` for details and
re-download instructions — **the spec has changed multiple times in ~7 months**, so re-check
nra.bg before a release. `spec/reference-g-vvv-2023/` is an older, non-authoritative 3rd-party
reference schema kept only for cross-reference — never build against it.

Tests locate these spec files via `TestPaths` (`tests/Saft.Bg.Tests/TestPaths.cs`), which walks up
from the test runner's working directory to find `Saft.Bg.sln` and resolves paths relative to the
repo root — use `TestPaths.Xsd` / `TestPaths.MonthlySample` / etc. rather than hardcoding paths in
new tests.

## Target frameworks

Multi-targeted (`netstandard2.0` + `net8.0`) for maximum embeddability in vendor codebases (.NET
Framework 4.6.1+, .NET Core 2+, .NET 5-9, Mono). `System.ComponentModel.Annotations` is only
referenced on `netstandard2.0` (in-box on net8.0) — keep any new dependency conditional the same way
if it's only needed for one TFM.
