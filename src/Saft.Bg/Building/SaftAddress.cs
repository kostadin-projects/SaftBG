using System;

namespace Saft.Bg.Building
{
    /// <summary>A postal address (maps to the SAF-T <c>AddressStructure</c>).</summary>
    public sealed class SaftAddress
    {
        /// <summary>Creates an address. <paramref name="country"/> is an ISO 3166-1 alpha-2 code (e.g. "BG").</summary>
        public SaftAddress(
            string streetName,
            string number,
            string city,
            string postalCode,
            string country = "BG",
            SaftAddressType addressType = SaftAddressType.StreetAddress)
        {
            StreetName = Guard.NotNullOrWhiteSpace(streetName, nameof(streetName));
            Number = Guard.NotNullOrWhiteSpace(number, nameof(number));
            City = Guard.NotNullOrWhiteSpace(city, nameof(city));
            PostalCode = Guard.NotNullOrWhiteSpace(postalCode, nameof(postalCode));
            Country = Guard.NotNullOrWhiteSpace(country, nameof(country));
            AddressType = addressType;
        }

        /// <summary>Street name.</summary>
        public string StreetName { get; }

        /// <summary>House / building number.</summary>
        public string Number { get; }

        /// <summary>City / settlement.</summary>
        public string City { get; }

        /// <summary>Postal code.</summary>
        public string PostalCode { get; }

        /// <summary>ISO 3166-1 alpha-2 country code.</summary>
        public string Country { get; }

        /// <summary>Kind of address.</summary>
        public SaftAddressType AddressType { get; }
    }

    /// <summary>The address kinds allowed by the SAF-T schema.</summary>
    public enum SaftAddressType
    {
        /// <summary>Physical street address.</summary>
        StreetAddress,

        /// <summary>Postal (mailing) address.</summary>
        PostalAddress,

        /// <summary>Billing address.</summary>
        BillingAddress,

        /// <summary>Ship-to address.</summary>
        ShipToAddress,

        /// <summary>Ship-from address.</summary>
        ShipFromAddress,
    }
}
