# Saft.Bg

Embeddable .NET library to **generate and validate Bulgarian SAF-T** (НАП — Standard Audit File for Tax)
documents against the official NRA schema **V_1.0.2**.

Targeted at ERP / accounting software vendors and software houses that must add SAF-T reporting for the
2026–2030 rollout (see `spec/`).

## Status

Early spike. The core read / validate / write pipeline is proven against the official NRA samples:

- ✅ Official XSD **V_1.0.2** loads and compiles (1198 type/element definitions)
- ✅ All three official sample files (Monthly / Annual / OnDemand) are schema-valid
- ✅ Strongly-typed models (generated from the XSD) deserialize a real NRA sample
- ✅ **Round-trip**: model → serialized XML stays schema-valid
- ✅ Clean vendor-facing **builder** (`SaftDocumentBuilder`) assembles a **fully schema-valid Header**
  from simple input (validator-driven; the complete strict Header block validates)
- ✅ **First fully schema-valid SAF-T file built from scratch** (Annual document: fixed assets +
  asset transactions) — proves the end-to-end generate path
- ✅ **Monthly chart-of-accounts** builder section (`AddAccount` / `SaftAccount`) — the schema-valid
  `GeneralLedgerAccounts` block, including the NRA grouping nomenclature mapping (the core domain value)
- ✅ **All six Monthly master-file tables** build schema-valid: GeneralLedgerAccounts, Customers,
  Suppliers, TaxTable, UOMTable, Products (`AddAccount`/`AddCustomer`/`AddSupplier`/`AddTaxCode`/
  `AddUnitOfMeasure`/`AddProduct`)
- ✅ **GeneralLedgerEntries** (`AddJournal`, with per-line tax) — library computes the control totals
  (NumberOfEntries / TotalDebit / TotalCredit); and **CorrespondingAccountsReport** (`AddCorrespondingAccount`)
- ✅ **SourceDocumentsMonthly** — sales invoices, purchase invoices and payments (`AddSalesInvoice` /
  `AddPurchaseInvoice` / `AddPayment`), with computed document/section totals
- ✅ **A complete Monthly document is fully schema-valid, built from scratch** — six master tables +
  GL entries + corresponding-accounts report + source documents, validated against the official NRA XSD
- ✅ **NRA nomenclatures** (the domain moat): the standardized chart-of-accounts taxonomy (360 codes,
  embedded from the official НАП data) plus invoice-type and VAT tax-type code lists, with validation —
  e.g. an `Account` is rejected if its `GroupingCode` is not a known NRA account

### Key finding: the BG SAF-T schema is very strict

Most elements are mandatory (`minOccurs=1`), even where empty values are allowed, and the generated
`[Required]` annotations under-report this — the **XSD validator is the source of truth**. A valid file
needs the full `Header` block **and** a populated `MasterFiles` section (≥1 `Account`, `Customer`,
`Supplier`, `TaxTableEntry`, `UOMTableEntry`, `Product`) plus GL entries. This raises the build-out effort
— and the product value, since vendors will not want to hand-assemble this. The next phase grows the
builder section-by-section, driven by the validator.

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
