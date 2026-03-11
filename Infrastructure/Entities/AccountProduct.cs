using System;
using System.Collections.Generic;
using Domain.Common;
using Domain.Entities;

namespace Infrastructure.Entities
{
    public enum ProductStatus
    {
        Active = 0,
        Deprecated = 1,
        Disabled = 2,
        Pending = 3
    }

    public class AccountProduct : TimestampedEntity
    {
        // Business code identifier for the product (PK)
        public string Code { get; private init; } = null!;

        public string Name { get; private init; } = null!;
        public string? Description { get; private set; }

        // Currency for the product (ISO 4217 code)
        public string CurrencyCode { get; private init; } = null!;
        public Currency Currency { get; private init; } = null!;

        // Optional availability window
        public DateTime? From { get; private set; }
        public DateTime? To { get; private set; }

        // Lifecycle status for the product. Stored as an enum (int) in the DB by default.
        public ProductStatus Status { get; private set; } = ProductStatus.Active;
        // CreatedAt/UpdatedAt inherited from TimestampedEntity

        // Accounts that reference this product
        public ICollection<Account> Accounts { get; private init; } = [];

        private AccountProduct()
        {
        }

        public AccountProduct(string code, string name, Currency currency)
        {
            ArgumentNullException.ThrowIfNull(code);
            ArgumentNullException.ThrowIfNull(name);
            ArgumentNullException.ThrowIfNull(currency);

            Code = code;
            Name = name;
            Currency = currency;
            CurrencyCode = currency.Code;
        }
    }
}
