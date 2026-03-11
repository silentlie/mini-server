using System;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.ValueObjects;
using Domain.Entities;

namespace Infrastructure.Entities
{
    public class Transaction : TimestampedEntity
    {
        public Guid Id { get; private init; } = Guid.NewGuid();

        public Guid FromAccountId { get; private init; }
        public Account FromAccount { get; private init; } = null!;

        public Guid ToAccountId { get; private init; }
        public Account ToAccount { get; private init; } = null!;

        public decimal Amount { get; private init; }

        // Currency for this transaction (ISO 4217 code)
        public string CurrencyCode { get; private init; } = null!;
        public Currency Currency { get; private init; } = null!;

        /// <summary>
        /// Computed Money value built from Amount and Currency. This property does
        /// not store a Money instance; it constructs one on get. The init accessor
        /// allows initializing the Transaction from a Money value which will set
        /// the Amount, Currency and CurrencyCode fields appropriately.
        /// </summary>
        [NotMapped]
        public Money Money
        {
            get => new(Amount, Currency);
        }

        // CreatedAt/UpdatedAt inherited from TimestampedEntity
        public string? Description { get; private init; }

        // Parameterless ctor for EF and serializers
        // Initialize non-nullable navigation/currency properties with null-forgiving/defaults
        // EF will populate these when materializing the entity.
        protected Transaction()
        {
            FromAccount = null!;
            ToAccount = null!;
            Currency = null!;
            CurrencyCode = string.Empty;
        }

        /// <summary>
        /// Create a new Transaction using Account objects and a Money value.
        /// </summary>
        public Transaction(Account fromAccount, Account toAccount, Money money, string? description = null)
        {
            ArgumentNullException.ThrowIfNull(fromAccount, nameof(fromAccount));
            ArgumentNullException.ThrowIfNull(toAccount, nameof(toAccount));
            ArgumentNullException.ThrowIfNull(money.Currency, nameof(money.Currency));
            FromAccount = fromAccount;
            ToAccount = toAccount;
            FromAccountId = fromAccount.Id;
            ToAccountId = toAccount.Id;
            Amount = money.Amount;
            Currency = money.Currency;
            CurrencyCode = money.Currency.Code;
            Description = description;
        }
    }
}
