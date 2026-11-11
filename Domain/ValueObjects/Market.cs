using migApp.Shared.Domain.Errors;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Results;
using System.Collections.Generic;
using System.Linq;
using static migApp.Shared.Results.ResultFactory;

namespace migApp.Shared.Domain.ValueObjects;

public sealed class Market : ValueObject
{
    public const int CodeLength = 2;

    public string Code { get; }
    public Currency Currency { get; }

    private Market(string code, Currency currency)
    {
        Code = code;
        Currency = currency;
    }

    public static readonly Market RU = new("RU", Currency.RUB);
    public static readonly Market DE = new("DE", Currency.EUR);
    public static readonly Market FR = new("FR", Currency.EUR);
    public static readonly Market BY = new("BY", Currency.BYN);
    public static readonly Market US = new("US", Currency.USD);

    private static readonly IReadOnlyDictionary<string, Market> _supported =
        new[] { RU, DE, FR, BY, US }.ToDictionary(m => m.Code);

    public static IReadOnlyCollection<Market> All => [.. _supported.Values];

    public static IResult<Market> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Fail<Market>(MarketErrors.CodeIsRequired());

        code = code.Trim();

        if (code.Length != CodeLength || !code.All(char.IsAsciiLetter))
            return Fail<Market>(MarketErrors.InvalidFormat());

        return _supported.TryGetValue(code.ToUpperInvariant(), out var market)
            ? Ok(market)
            : Fail<Market>(MarketErrors.UnsupportedMarket());
    }

    public override IEnumerable<object> GetAtomicValues() => [Code];

    public override string ToString() => Code;
    public static implicit operator string(Market market) => market.ToString();
}