using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        private readonly List<SaftAccount> _accounts = new List<SaftAccount>();
        private readonly List<SaftCustomer> _customers = new List<SaftCustomer>();
        private readonly List<SaftSupplier> _suppliers = new List<SaftSupplier>();
        private readonly List<SaftTaxCode> _taxCodes = new List<SaftTaxCode>();
        private readonly List<SaftUnitOfMeasure> _unitsOfMeasure = new List<SaftUnitOfMeasure>();
        private readonly List<SaftProduct> _products = new List<SaftProduct>();
        private readonly List<SaftJournal> _journals = new List<SaftJournal>();
        private readonly List<SaftCorrespondingAccount> _correspondingAccounts = new List<SaftCorrespondingAccount>();
        private readonly List<SaftInvoice> _salesInvoices = new List<SaftInvoice>();
        private readonly List<SaftInvoice> _purchaseInvoices = new List<SaftInvoice>();
        private readonly List<SaftPayment> _payments = new List<SaftPayment>();

        private const string DefaultCurrency = "EUR";

        /// <inheritdoc />
        public ISaftDocumentBuilder WithHeader(SaftHeaderInfo header)
        {
            _header = Guard.NotNull(header, nameof(header));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddAccount(SaftAccount account)
        {
            _accounts.Add(Guard.NotNull(account, nameof(account)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddCustomer(SaftCustomer customer)
        {
            _customers.Add(Guard.NotNull(customer, nameof(customer)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddSupplier(SaftSupplier supplier)
        {
            _suppliers.Add(Guard.NotNull(supplier, nameof(supplier)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddTaxCode(SaftTaxCode taxCode)
        {
            _taxCodes.Add(Guard.NotNull(taxCode, nameof(taxCode)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddUnitOfMeasure(SaftUnitOfMeasure unitOfMeasure)
        {
            _unitsOfMeasure.Add(Guard.NotNull(unitOfMeasure, nameof(unitOfMeasure)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddProduct(SaftProduct product)
        {
            _products.Add(Guard.NotNull(product, nameof(product)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddJournal(SaftJournal journal)
        {
            _journals.Add(Guard.NotNull(journal, nameof(journal)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddCorrespondingAccount(SaftCorrespondingAccount correspondingAccount)
        {
            _correspondingAccounts.Add(Guard.NotNull(correspondingAccount, nameof(correspondingAccount)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddSalesInvoice(SaftInvoice invoice)
        {
            _salesInvoices.Add(Guard.NotNull(invoice, nameof(invoice)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddPurchaseInvoice(SaftInvoice invoice)
        {
            _purchaseInvoices.Add(Guard.NotNull(invoice, nameof(invoice)));
            return this;
        }

        /// <inheritdoc />
        public ISaftDocumentBuilder AddPayment(SaftPayment payment)
        {
            _payments.Add(Guard.NotNull(payment, nameof(payment)));
            return this;
        }

        /// <inheritdoc />
        public AuditFile Build()
        {
            var header = _header
                ?? throw new InvalidOperationException("Header is required. Call WithHeader(...) before Build().");

            // NOTE: A schema-valid Monthly file also requires the other master-file tables
            // (Customers, Suppliers, TaxTable, UOMTable, Products) plus GL entries and source
            // documents. Those sections are built out in subsequent steps.
            var audit = new AuditFile
            {
                Header = MapHeader(header),
            };

            if (_accounts.Count > 0 || _customers.Count > 0 || _suppliers.Count > 0
                || _taxCodes.Count > 0 || _unitsOfMeasure.Count > 0 || _products.Count > 0)
            {
                audit.MasterFilesMonthly = MapMonthlyMasterFiles();
            }

            if (_journals.Count > 0)
            {
                audit.GeneralLedgerEntries = MapGeneralLedgerEntries();
            }

            foreach (var correspondingAccount in _correspondingAccounts)
            {
                audit.CorrespondingAccountsReport.Add(MapCorrespondingAccount(correspondingAccount, header));
            }

            if (_salesInvoices.Count > 0 || _purchaseInvoices.Count > 0 || _payments.Count > 0)
            {
                audit.SourceDocumentsMonthly = MapSourceDocuments(header);
            }

            return audit;
        }

        private Payments MapPayments()
        {
            var payments = new Payments
            {
                NumberOfEntries = _payments.Count.ToString(CultureInfo.InvariantCulture),
                TotalDebit = _payments.Where(p => p.IsDebit).Sum(p => p.Amount),
                TotalCredit = _payments.Where(p => !p.IsDebit).Sum(p => p.Amount),
            };
            foreach (var payment in _payments)
            {
                payments.Payment.Add(MapPayment(payment));
            }

            return payments;
        }

        private static PaymentsPayment MapPayment(SaftPayment p)
        {
            var payment = new PaymentsPayment
            {
                PaymentRefNo = p.PaymentRefNo,
                Period = p.PaymentDate.Month.ToString(CultureInfo.InvariantCulture),
                PeriodYear = p.PaymentDate.Year.ToString(CultureInfo.InvariantCulture),
                TransactionId = p.TransactionId,
                TransactionDate = p.PaymentDate,
                PaymentMethod = p.PaymentMethod,
                Description = p.Description,
                BatchId = "0",
                SystemId = p.PaymentRefNo,
                SourceId = p.SourceId,
            };

            var line = new PaymentsPaymentPaymentLine
            {
                LineNumber = "1",
                SourceDocumentId = p.SourceId,
                AccountId = p.AccountId,
                CustomerId = string.Empty,
                SupplierId = string.Empty,
                Description = p.Description,
                PaymentLineAmount = MapAmount(p.Amount),
                DebitCreditIndicator = p.IsDebit
                    ? PaymentsPaymentPaymentLineDebitCreditIndicator.D
                    : PaymentsPaymentPaymentLineDebitCreditIndicator.C,
            };
            line.TaxInformation.Add(new TaxInformationStructure
            {
                TaxType = p.TaxType,
                TaxCode = p.TaxCode,
                TaxAmount = MapAmount(p.TaxAmount),
            });
            payment.PaymentLine.Add(line);
            return payment;
        }

        private SourceDocumentsMonthly MapSourceDocuments(SaftHeaderInfo header)
        {
            var sales = new SalesInvoices
            {
                NumberOfEntries = _salesInvoices.Count.ToString(CultureInfo.InvariantCulture),
                TotalDebit = 0m,
                TotalCredit = _salesInvoices.SelectMany(i => i.Lines).Sum(l => l.LineAmount),
            };
            foreach (var invoice in _salesInvoices)
            {
                sales.Invoice.Add(MapInvoice(invoice, header));
            }

            var purchases = new PurchaseInvoices
            {
                NumberOfEntries = _purchaseInvoices.Count.ToString(CultureInfo.InvariantCulture),
                TotalDebit = _purchaseInvoices.SelectMany(i => i.Lines).Sum(l => l.LineAmount),
                TotalCredit = 0m,
            };
            foreach (var invoice in _purchaseInvoices)
            {
                purchases.Invoice.Add(MapInvoice(invoice, header));
            }

            return new SourceDocumentsMonthly
            {
                SalesInvoices = sales,
                Payments = MapPayments(),
                PurchaseInvoices = purchases,
            };
        }

        private static InvoiceStructure MapInvoice(SaftInvoice inv, SaftHeaderInfo header)
        {
            var invoice = new InvoiceStructure
            {
                InvoiceNo = inv.InvoiceNo,
                CustomerInfo = new InvoiceStructureCustomerInfo
                {
                    CustomerId = inv.CustomerId,
                    Name = inv.CustomerName,
                    BillingAddress = MapAddress(inv.CustomerAddress),
                },
                AccountId = inv.AccountId,
                BranchStoreNumber = "0",
                Period = inv.InvoiceDate.Month.ToString(CultureInfo.InvariantCulture),
                PeriodYear = inv.InvoiceDate.Year.ToString(CultureInfo.InvariantCulture),
                InvoiceDate = inv.InvoiceDate,
                InvoiceType = inv.InvoiceType,
                SourceId = inv.SourceId,
                GlPostingDate = inv.InvoiceDate,
                BatchId = "0",
                SystemId = inv.InvoiceNo,
                TransactionId = inv.TransactionId,
            };

            foreach (var line in inv.Lines)
            {
                invoice.InvoiceLine.Add(MapInvoiceLine(line));
            }

            invoice.InvoiceDocumentTotals = MapInvoiceTotals(inv);
            return invoice;
        }

        private static InvoiceStructureInvoiceLine MapInvoiceLine(SaftInvoiceLine line)
        {
            var mapped = new InvoiceStructureInvoiceLine
            {
                LineNumber = line.LineNumber,
                AccountId = line.AccountId,
                GoodsServicesId = line.GoodsServicesId,
                ProductCode = line.ProductCode,
                ProductDescription = line.ProductDescription,
                Quantity = line.Quantity,
                InvoiceUom = line.UnitOfMeasure,
                UnitPrice = line.UnitPrice,
                Description = line.ProductDescription,
                InvoiceLineAmount = MapAmount(line.LineAmount),
                DebitCreditIndicator = InvoiceStructureInvoiceLineDebitCreditIndicator.C,
            };
            mapped.TaxInformation.Add(new TaxInformationStructure
            {
                TaxType = line.TaxType,
                TaxCode = line.TaxCode,
                TaxAmount = MapAmount(line.TaxAmount),
            });
            return mapped;
        }

        private static InvoiceStructureInvoiceDocumentTotals MapInvoiceTotals(SaftInvoice inv)
        {
            decimal net = inv.Lines.Sum(l => l.LineAmount);
            decimal tax = inv.Lines.Sum(l => l.TaxAmount);
            var totals = new InvoiceStructureInvoiceDocumentTotals
            {
                NetTotal = net,
                GrossTotal = net + tax,
            };
            totals.TaxInformationTotals.Add(new TaxInformationStructure
            {
                TaxType = inv.Lines[0].TaxType,
                TaxCode = inv.Lines[0].TaxCode,
                TaxAmount = MapAmount(tax),
            });
            return totals;
        }

        private static CorrespondingAccountsReportCorrespondingAccountReport MapCorrespondingAccount(
            SaftCorrespondingAccount c, SaftHeaderInfo header)
        {
            var report = new CorrespondingAccountsReportCorrespondingAccountReport
            {
                LineNo = c.LineNo,
                Period = header.Period.StartMonth.ToString(CultureInfo.InvariantCulture),
                PeriodYear = header.Period.StartYear.ToString(CultureInfo.InvariantCulture),
                AccountId = c.AccountId,
                DebitOpeningBalance = c.OpeningDebit,
                CreditOpeningBalance = c.OpeningCredit,
                TotalDebitClosingBalance = c.ClosingDebit,
                TotalCreditClosingBalance = c.ClosingCredit,
            };

            foreach (var entry in c.Entries)
            {
                report.CorrespondingAccountStructure.Add(
                    new CorrespondingAccountsReportCorrespondingAccountReportCorrespondingAccountStructure
                    {
                        CorrespondingAccountId = entry.CorrespondingAccountId,
                        DebitTurnover = entry.DebitTurnover,
                        CreditTurnover = entry.CreditTurnover,
                    });
            }

            return report;
        }

        private GeneralLedgerEntries MapGeneralLedgerEntries()
        {
            var entries = new GeneralLedgerEntries();

            int numberOfEntries = 0;
            decimal totalDebit = 0m;
            decimal totalCredit = 0m;

            foreach (var journal in _journals)
            {
                var mappedJournal = new GeneralLedgerEntriesJournal
                {
                    JournalId = journal.JournalId,
                    Description = journal.Description,
                    Type = journal.Type,
                };

                foreach (var entry in journal.Entries)
                {
                    numberOfEntries++;
                    mappedJournal.Transaction.Add(MapTransaction(entry));
                    foreach (var line in entry.Lines)
                    {
                        totalDebit += line.Debit;
                        totalCredit += line.Credit;
                    }
                }

                entries.Journal.Add(mappedJournal);
            }

            // Control totals computed from the data (the library guarantees they reconcile).
            entries.NumberOfEntries = numberOfEntries.ToString(CultureInfo.InvariantCulture);
            entries.TotalDebit = totalDebit;
            entries.TotalCredit = totalCredit;
            return entries;
        }

        private static GeneralLedgerEntriesJournalTransaction MapTransaction(SaftJournalEntry e)
        {
            var transaction = new GeneralLedgerEntriesJournalTransaction
            {
                TransactionId = e.TransactionId,
                Period = e.TransactionDate.Month.ToString(CultureInfo.InvariantCulture),
                PeriodYear = e.TransactionDate.Year.ToString(CultureInfo.InvariantCulture),
                TransactionDate = e.TransactionDate,
                SourceId = e.SourceId,
                Description = e.Description,
                // CustomerID/SupplierID are schema-mandatory at transaction level; empty for a
                // plain GL transaction with no single counterparty.
                CustomerId = string.Empty,
                SupplierId = string.Empty,
            };

            foreach (var line in e.Lines)
            {
                transaction.TransactionLine.Add(MapTransactionLine(line, e.SourceId));
            }

            return transaction;
        }

        private static GeneralLedgerEntriesJournalTransactionTransactionLine MapTransactionLine(
            SaftJournalLine line, string sourceDocumentId)
        {
            var mapped = new GeneralLedgerEntriesJournalTransactionTransactionLine
            {
                RecordId = line.RecordId,
                AccountId = line.AccountId,
                TaxpayerAccountId = line.AccountId,
                SourceDocumentId = sourceDocumentId,
                CustomerId = string.Empty,
                SupplierId = string.Empty,
                Description = line.Description,
            };

            if (line.IsDebit)
            {
                mapped.DebitAmount = MapAmount(line.Debit);
            }
            else
            {
                mapped.CreditAmount = MapAmount(line.Credit);
            }

            // TaxInformation is schema-mandatory per line.
            mapped.TaxInformation.Add(new TaxInformationStructure
            {
                TaxType = line.TaxType,
                TaxCode = line.TaxCode,
                TaxAmount = MapAmount(line.TaxAmount),
            });

            return mapped;
        }

        private static AmountStructure MapAmount(decimal amount)
        {
            return new AmountStructure
            {
                Amount = amount,
                CurrencyCode = DefaultCurrency,
                CurrencyAmount = amount,
            };
        }

        private MasterFilesMonthly MapMonthlyMasterFiles()
        {
            var monthly = new MasterFilesMonthly();
            foreach (var account in _accounts)
            {
                monthly.GeneralLedgerAccounts.Add(MapAccount(account));
            }

            foreach (var customer in _customers)
            {
                monthly.Customers.Add(MapCustomer(customer));
            }

            foreach (var supplier in _suppliers)
            {
                monthly.Suppliers.Add(MapSupplier(supplier));
            }

            foreach (var taxCode in _taxCodes)
            {
                monthly.TaxTable.Add(MapTaxCode(taxCode));
            }

            foreach (var uom in _unitsOfMeasure)
            {
                monthly.UomTable.Add(new UomTableUomTableEntry
                {
                    UnitOfMeasure = uom.UnitOfMeasure,
                    Description = uom.Description,
                });
            }

            foreach (var product in _products)
            {
                monthly.Products.Add(new ProductsProduct
                {
                    ProductCode = product.ProductCode,
                    GoodsServicesId = product.GoodsServicesId,
                    ProductGroup = product.ProductGroup,
                    Description = product.Description,
                    ProductCommodityCode = product.CommodityCode,
                    UomBase = product.UnitOfMeasureBase,
                    UomStandard = product.UnitOfMeasureBase,
                });
            }

            return monthly;
        }

        private static TaxTableTaxTableEntry MapTaxCode(SaftTaxCode t)
        {
            var entry = new TaxTableTaxTableEntry
            {
                TaxType = t.TaxType,
                Description = t.Description,
            };
            entry.TaxCodeDetails.Add(new TaxTableTaxTableEntryTaxCodeDetails
            {
                TaxCode = t.TaxCode,
                Description = t.Description,
                TaxPercentageValue = t.TaxPercentage,
                TaxPercentageValueSpecified = true,
            });
            return entry;
        }

        private static SuppliersSupplier MapSupplier(SaftSupplier s)
        {
            var supplier = new SuppliersSupplier
            {
                CompanyStructure = MapCompanyStructure(s.RegistrationNumber, s.Name, s.Name, s.Address),
                SupplierId = s.SupplierId,
                AccountId = s.AccountId,
            };
            // Suppliers normally carry a credit balance.
            supplier.OpeningCreditBalanceValue = s.OpeningBalance;
            supplier.OpeningCreditBalanceValueSpecified = true;
            supplier.ClosingCreditBalanceValue = s.ClosingBalance;
            supplier.ClosingCreditBalanceValueSpecified = true;
            return supplier;
        }

        private static CustomersCustomer MapCustomer(SaftCustomer c)
        {
            var customer = new CustomersCustomer
            {
                CompanyStructure = MapCompanyStructure(c.RegistrationNumber, c.Name, c.NameLatin, c.Address),
                CustomerId = c.CustomerId,
                AccountId = c.AccountId,
            };
            // Customers normally carry a debit balance.
            customer.OpeningDebitBalanceValue = c.OpeningBalance;
            customer.OpeningDebitBalanceValueSpecified = true;
            customer.ClosingDebitBalanceValue = c.ClosingBalance;
            customer.ClosingDebitBalanceValueSpecified = true;
            return customer;
        }

        private static CompanyStructure MapCompanyStructure(
            string registrationNumber, string name, string nameLatin, SaftAddress address)
        {
            // Name vs NameLatin is an xs:choice — provide exactly one. We use the (Cyrillic) Name.
            var company = new CompanyStructure
            {
                RegistrationNumber = registrationNumber,
                Name = name,
            };
            company.Address.Add(MapAddress(address));
            return company;
        }

        private static AddressStructure MapAddress(SaftAddress address)
        {
            return new AddressStructure
            {
                StreetName = address.StreetName,
                Number = address.Number,
                City = address.City,
                PostalCode = address.PostalCode,
                Country = address.Country,
                AddressType = MapAddressType(address.AddressType),
            };
        }

        private static GeneralLedgerAccountsAccount MapAccount(SaftAccount a)
        {
            var account = new GeneralLedgerAccountsAccount
            {
                AccountId = a.AccountId,
                AccountDescription = a.Description,
                TaxpayerAccountId = a.TaxpayerAccountId,
                GroupingCategory = a.GroupingCategory,
                GroupingCode = a.GroupingCode,
                AccountType = MapAccountType(a.AccountType),
            };

            // Balances are a debit/credit choice; passive accounts carry credit balances,
            // active and bifunctional accounts carry debit balances.
            if (a.AccountType == SaftAccountType.Passive)
            {
                account.OpeningCreditBalanceValue = a.OpeningBalance;
                account.OpeningCreditBalanceValueSpecified = true;
                account.ClosingCreditBalanceValue = a.ClosingBalance;
                account.ClosingCreditBalanceValueSpecified = true;
            }
            else
            {
                account.OpeningDebitBalanceValue = a.OpeningBalance;
                account.OpeningDebitBalanceValueSpecified = true;
                account.ClosingDebitBalanceValue = a.ClosingBalance;
                account.ClosingDebitBalanceValueSpecified = true;
            }

            return account;
        }

        private static GeneralLedgerAccountsAccountAccountType MapAccountType(SaftAccountType type)
        {
            switch (type)
            {
                case SaftAccountType.Active: return GeneralLedgerAccountsAccountAccountType.Active;
                case SaftAccountType.Passive: return GeneralLedgerAccountsAccountAccountType.Passive;
                case SaftAccountType.Bifunctional: return GeneralLedgerAccountsAccountAccountType.Bifunctional;
                default: throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown account type.");
            }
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

            company.Address.Add(MapAddress(c.Address));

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
