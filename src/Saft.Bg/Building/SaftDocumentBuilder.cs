using System;
using System.Globalization;
using Saft.Bg.Schema;

namespace Saft.Bg.Building
{
    /// <summary>
    /// Default <see cref="ISaftDocumentBuilder"/>. Maps the clean input model onto the generated
    /// schema types, supplying the required nomenclature codes so the result is schema-valid.
    /// </summary>
    public sealed class SaftDocumentBuilder : ISaftDocumentBuilder
    {
        private SaftHeaderInfo? _header;

        /// <inheritdoc />
        public ISaftDocumentBuilder WithHeader(SaftHeaderInfo header)
        {
            _header = Guard.NotNull(header, nameof(header));
            return this;
        }

        /// <inheritdoc />
        public AuditFile Build()
        {
            var header = _header
                ?? throw new InvalidOperationException("Header is required. Call WithHeader(...) before Build().");

            // NOTE: A schema-valid SAF-T file also requires a populated MasterFiles section
            // (≥1 Account, Customer, Supplier, TaxTableEntry, UOMTableEntry, Product) plus GL entries.
            // The BG schema is very strict — that body is built out in the next phase.
            return new AuditFile
            {
                Header = MapHeader(header),
            };
        }

        private static AuditFileHeader MapHeader(SaftHeaderInfo h)
        {
            return new AuditFileHeader
            {
                AuditFileVersion = h.AuditFileVersion,
                AuditFileCountry = h.Country,
                AuditFileRegion = h.Region,
                AuditFileDateCreated = h.DateCreated,
                SoftwareCompanyName = h.Software.CompanyName,
                SoftwareId = h.Software.Id,
                SoftwareVersion = h.Software.Version,
                Company = MapCompany(h.Company),
                Ownership = MapOwnership(h.Company),
                DefaultCurrencyCode = HeaderStructureDefaultCurrencyCode.Eur,
                // "A" = general accounting basis (vs BANK / INSURANCE specialised bases).
                TaxAccountingBasis = AuditFileHeaderTaxAccountingBasis.A,
                SelectionCriteria = MapSelectionCriteria(h),
            };
        }

        private static CompanyHeaderStructure MapCompany(SaftCompanyInfo c)
        {
            // Address and TaxRegistration are repeating elements (read-only collections), so we add to them.
            var company = new CompanyHeaderStructure
            {
                RegistrationNumber = c.RegistrationNumber,
                Name = c.Name,
            };

            company.Address.Add(new AddressStructure
            {
                StreetName = c.Address.StreetName,
                Number = c.Address.Number,
                City = c.Address.City,
                PostalCode = c.Address.PostalCode,
                Country = c.Address.Country,
                AddressType = MapAddressType(c.Address.AddressType),
            });

            var contactPerson = new PersonNameStructure
            {
                FirstName = c.ContactFirstName,
                LastName = c.ContactLastName,
            };
            // OtherTitles is schema-mandatory (>=1); no business value here, so emit a placeholder.
            contactPerson.OtherTitles.Add("-");
            company.Contact.Add(new ContactInformationStructure { ContactPerson = contactPerson });

            company.TaxRegistration.Add(new TaxIdStructure
            {
                TaxRegistrationNumber = c.TaxRegistrationNumber,
                TaxNumber = c.TaxNumber,
            });

            // BankAccount is a choice: IBAN branch (used here) vs AccountNumber + SortCode branch.
            company.BankAccount.Add(new BankAccountStructure
            {
                IbanNumber = c.BankAccount.Iban,
                AccountName = c.BankAccount.AccountName,
            });

            return company;
        }

        private static OwnershipStructure MapOwnership(SaftCompanyInfo c)
        {
            // 2 = the company is not part of a group. Modelled as a proper nomenclature later.
            var ownership = new OwnershipStructure
            {
                IsPartOfGroup = OwnershipStructureIsPartOfGroup.Item2,
            };
            ownership.BeneficialOwnerNameCyrillicBg.Add(c.BeneficialOwnerName);

            // The ultimate-owner block is schema-mandatory. For a stand-alone company the company is
            // its own ultimate owner; foreign fields are placeholders pending a proper ownership model.
            // TODO: model beneficial/ultimate ownership disclosure as first-class input.
            ownership.UltimateOwnerNameCyrillicBg.Add(c.BeneficialOwnerName);
            ownership.UltimateOwnerUicbg.Add(c.RegistrationNumber);
            ownership.UltimateOwnerNameCyrillicForeign.Add(c.BeneficialOwnerName);
            ownership.UltimateOwnerNameLatinForeign.Add(c.BeneficialOwnerName);
            ownership.CountryForeign.Add(c.Address.Country);

            return ownership;
        }

        private static SelectionCriteriaStructure MapSelectionCriteria(SaftHeaderInfo h)
        {
            return new SelectionCriteriaStructure
            {
                TaxReportingJurisdiction = h.TaxReportingJurisdiction,
                PeriodStart = h.Period.StartMonth.ToString(CultureInfo.InvariantCulture),
                PeriodStartYear = h.Period.StartYear.ToString(CultureInfo.InvariantCulture),
                PeriodEnd = h.Period.EndMonth.ToString(CultureInfo.InvariantCulture),
                PeriodEndYear = h.Period.EndYear.ToString(CultureInfo.InvariantCulture),
            };
        }

        private static AddressStructureAddressType MapAddressType(SaftAddressType type)
        {
            switch (type)
            {
                case SaftAddressType.StreetAddress: return AddressStructureAddressType.StreetAddress;
                case SaftAddressType.PostalAddress: return AddressStructureAddressType.PostalAddress;
                case SaftAddressType.BillingAddress: return AddressStructureAddressType.BillingAddress;
                case SaftAddressType.ShipToAddress: return AddressStructureAddressType.ShipToAddress;
                case SaftAddressType.ShipFromAddress: return AddressStructureAddressType.ShipFromAddress;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown address type.");
            }
        }
    }
}
