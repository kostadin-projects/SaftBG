# Saft.Bg

Embeddable .NET library to **generate and validate Bulgarian SAF-T** (НАП — Standard Audit File for Tax)
documents against the official NRA schema **V_1.0.2**.

Intended for ERP and accounting software that needs to produce SAF-T reports for Bulgaria's 2026–2030
rollout (see `spec/`).

## Status

Early stage (`0.1.0-alpha`). The core read / validate / write pipeline is tested against the official
NRA samples:

- ✅ Official XSD **V_1.0.2** loads and compiles (1198 type/element definitions)
- ✅ All three official sample files (Monthly / Annual / OnDemand) are schema-valid
- ✅ Strongly-typed models (generated from the XSD) deserialize a real NRA sample
- ✅ **Round-trip**: model → serialized XML stays schema-valid
- ✅ A simple **builder** API (`SaftDocumentBuilder`) assembles a **fully schema-valid Header**
  from simple input (validator-driven; the complete strict Header block validates)
- ✅ **First fully schema-valid SAF-T file built from scratch** (Annual document: fixed assets +
  asset transactions) — proves the end-to-end generate path
- ✅ **Monthly chart-of-accounts** builder section (`AddAccount` / `SaftAccount`) — the schema-valid
  `GeneralLedgerAccounts` block, including the mapping to the NRA account grouping codes
- ✅ **All six Monthly master-file tables** build schema-valid: GeneralLedgerAccounts, Customers,
  Suppliers, TaxTable, UOMTable, Products (`AddAccount`/`AddCustomer`/`AddSupplier`/`AddTaxCode`/
  `AddUnitOfMeasure`/`AddProduct`)
- ✅ **GeneralLedgerEntries** (`AddJournal`, with per-line tax) — library computes the control totals
  (NumberOfEntries / TotalDebit / TotalCredit); and **CorrespondingAccountsReport** (`AddCorrespondingAccount`)
- ✅ **SourceDocumentsMonthly** — sales invoices, purchase invoices and payments (`AddSalesInvoice` /
  `AddPurchaseInvoice` / `AddPayment`), with computed document/section totals
- ✅ **A complete Monthly document is fully schema-valid, built from scratch** — six master tables +
  GL entries + corresponding-accounts report + source documents, validated against the official NRA XSD
- ✅ **NRA nomenclatures**: the standardized chart-of-accounts taxonomy (360 codes,
  embedded from the official НАП data) plus invoice-type and VAT tax-type code lists, with validation —
  e.g. an `Account` is rejected if its `GroupingCode` is not a known NRA account

### Key finding: the BG SAF-T schema is very strict

Most elements are mandatory (`minOccurs=1`), even where empty values are allowed, and the generated
`[Required]` annotations under-report this — the **XSD validator is the source of truth**. A valid file
needs the full `Header` block **and** a populated `MasterFiles` section (≥1 `Account`, `Customer`,
`Supplier`, `TaxTableEntry`, `UOMTableEntry`, `Product`) plus GL entries. `SaftDocumentBuilder` fills in these
required sections from simple input, so callers don't have to assemble the XML structure by hand. Each
section is added and tested against the official XSD before the next one.

## Target frameworks

Multi-targeted for maximum embeddability:

- `netstandard2.0` — works in .NET Framework 4.6.1+, .NET Core 2+, .NET 5–9, Mono
- `net8.0` — modern consumers

## Architecture

Clean-architecture layering inside a single embeddable package (ports + implementations, SOLID):

```
src/Saft.Bg/
├─ Schema/ (Generated/)     # POCO models generated from the official XSD (xscgen)
├─ Validation/
│  ├─ ISaftValidator        # port
│  ├─ SaftValidationResult / SaftValidationMessage   # value objects
│  └─ Xsd/XsdSaftValidator  # XSD-schema validation strategy
└─ Serialization/
   ├─ ISaftReader / ISaftWriter        # ports (Interface Segregation)
   └─ Xml/XmlSaftSerializer            # XmlSerializer-based implementation
```

Two `ISaftValidator` strategies ship today — `Xsd/XsdSaftValidator` (schema structure) and
`BusinessRules/BusinessRulesSaftValidator` (cross-field rules the XSD can't express: double-entry
balance, control-total reconciliation, entry counts) — combined via `CompositeSaftValidator`.

## Specification

The binding NRA artifacts live under `spec/official-V_1.0.2/` (XSD, sample XML, structure definition,
format/reporting requirements). See `spec/README.md`. The spec evolves — re-check nra.bg before a release.

## Build & test

```bash
dotnet build
dotnet test
```

## License

MIT
