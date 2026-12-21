# spec/ — SAF-T BG specification artifacts

This folder holds the SAF-T schema/spec the library is built against.

## Layout

```
spec/
└─ official-V_1.0.2/        # official NRA files (XSD, samples, structure definition, PDFs)
```

## Status — OFFICIAL FILES PRESENT ✅

`official-V_1.0.2/` now holds the binding spec, downloaded **2026-06-27** from the NRA WebSphere portal
(via headless browser — the portal renders the real `/wps/wcm/connect/...` file URLs only after JS):

| File | Size | Notes |
|---|---|---|
| `SAFT_BG_Schema_V_1.0.2/BG_SAFT_Schema_V_1.0.2.xsd` | 251 KB | **The binding XSD.** `targetNamespace=mf:nra:dgti:dxxxx:declaration:v1`, `version="1.0.2"`, 1198 element/complexType defs |
| `SAFT_BG_Schema_V_1.0.2/VS_SAMPLE_AuditFile_Monthly_V_1.0.2.xml` | 164 KB | Monthly sample (GL, AR/AP, invoices, payments) |
| `SAFT_BG_Schema_V_1.0.2/VS_SAMPLE_AuditFile_Annual_V_1.0.xml` | 19 KB | Annual sample (fixed assets) |
| `SAFT_BG_Schema_V_1.0.2/VS_SAMPLE_AuditFile_OnDemand_V_1.0.xml` | 24 KB | On-demand sample (inventory) |
| `SAF-T_BG_Structure_Definition_V_1.0.2.xlsx` | 1.0 MB | Tabular field definitions / nomenclatures |
| `SAF-T_BG_Format_Reporting+_V_1.0.1.pdf` | 1.0 MB | Format & submission requirements (original NRA filename, with `+`) |
| `OECD+Guidelines+SAF-T+Schema.pdf` | 3.8 MB | OECD SAF-T schema guidelines (reference for the standard the BG XSD localizes) |
| `SAFT_BG_Schema_V_1.0.2.rar` | 44 KB | Original archive (schema + 3 samples), kept as-is |

**The library targets `official-V_1.0.2/`.**

## Re-downloading the official files

Source page: https://nra.bg/wps/portal/nra/proekti/sistema-za-schetovodno-otchitane/sistema-za-schetovodno-otchitane
The direct WCM file URLs require a browser session (curl returns an HTML interstitial), so download the
files from that page in a normal browser.

> The spec changed 3× in ~7 months (V_1.0.1 → V_1.0.2). Re-check the NRA page for newer orders before any release.
