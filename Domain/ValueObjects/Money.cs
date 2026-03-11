using System;
using System.Collections.Generic;
using Domain.Entities;

namespace Domain.ValueObjects
{
    /// <summary>
    /// Value object representing a monetary amount in a specific currency.
    /// Implemented as a readonly record struct for value-semantic efficiency.
    /// </summary>
    public readonly record struct Money : IComparable<Money>, IComparable
    {
        // Explicit properties to avoid issues with positional constructor duplication
        public decimal Amount { get; private init; }
        public Currency Currency { get; private init; }

        public Money(decimal amount, Currency currency)
        {
            ArgumentNullException.ThrowIfNull(currency);
            Currency = currency;
            Amount = decimal.Round(amount, Currency.DecimalPlaces, MidpointRounding.AwayFromZero);
        }

        private static void EnsureSameCurrency(in Money a, in Money b)
        {
            // Use record-equality for Currency so the Currency type controls
            // what equality means (recommended when Currency is a record).
            if (!EqualityComparer<Currency>.Default.Equals(a.Currency, b.Currency))
                throw new InvalidOperationException("Cannot operate on amounts with different currencies.");
        }

        /// <summary>
        /// Determine whether this Money and <paramref name="other"/> use the same
        /// currency (compares ISO currency code case-insensitively).
        /// </summary>
        public bool IsSameCurrency(Money other)
        {
            // Use null-tolerant comparisons in case a Money was default-initialized.
            return string.Equals(Currency?.Code, other.Currency?.Code, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Compare two Money values. Currencies must match (by ISO code) or an
        /// InvalidOperationException is thrown.
        /// </summary>
        public int CompareTo(Money other)
        {
            EnsureSameCurrency(this, other);
            return Amount.CompareTo(other.Amount);
        }

        int IComparable.CompareTo(object? obj)
        {
            if (obj is Money m) return CompareTo(m);
            throw new ArgumentException("Object is not a Money instance.", nameof(obj));
        }

        /// <summary>
        /// Add two Money values with the same currency.
        /// </summary>
        public static Money operator +(in Money a, in Money b)
        {
            EnsureSameCurrency(a, b);
            return new Money(a.Amount + b.Amount, a.Currency);
        }

        /// <summary>
        /// Subtract two Money values with the same currency.
        /// </summary>
        public static Money operator -(in Money a, in Money b)
        {
            EnsureSameCurrency(a, b);
            return new Money(a.Amount - b.Amount, a.Currency);
        }

        /// <summary>
        /// Unary negation.
        /// </summary>
        public static Money operator -(in Money a) => new(-a.Amount, a.Currency);

        /// <summary>
        /// Multiply monetary amount by a scalar factor.
        /// </summary>
        public static Money operator *(in Money a, decimal factor) => new(a.Amount * factor, a.Currency);

        public static Money operator *(decimal factor, in Money a) => a * factor;

        /// <summary>
        /// Divide monetary amount by a scalar divisor.
        /// </summary>
        public static Money operator /(in Money a, decimal divisor) => new(a.Amount / divisor, a.Currency);

        /// <summary>
        /// Divide two Money amounts (same currency) returning the scalar ratio (decimal).
        /// </summary>
        public static decimal operator /(in Money a, in Money b)
        {
            EnsureSameCurrency(a, b);
            return a.Amount / b.Amount;
        }

        /// <summary>
        /// Named Add method (convenience).
        /// </summary>
        public Money Add(Money other) => this + other;

        /// <summary>
        /// Named Subtract method (convenience).
        /// </summary>
        public Money Subtract(Money other) => this - other;

        /// <summary>
        /// Scale by a factor.
        /// </summary>
        public Money Multiply(decimal factor) => this * factor;

        /// <summary>
        /// Scale by dividing by a divisor.
        /// </summary>
        public Money Divide(decimal divisor) => this / divisor;

        /// <summary>
        /// Render as "{amount} {currencyCode}".
        /// </summary>
        public override string ToString() => $"{Amount} {Currency.Code}";
    }
}
