using migApp.Shared.Results;

namespace migApp.Shared.Domain.Errors;

public static class MarketErrors
{
    public static Error CodeIsRequired() =>
        Error.InvalidArgument(MarketErrorCodes.CodeIsRequired,
            "Market code is required.");

    public static Error InvalidFormat() =>
        Error.InvalidArgument(MarketErrorCodes.InvalidFormat,
            "Invalid market code format.");

    public static Error UnsupportedMarket() =>
        Error.InvalidArgument(MarketErrorCodes.UnsupportedMarket,
            "Unsupported market.");
}

public static class MarketErrorCodes
{
    public const string CodeIsRequired = "Market.CodeIsRequired";
    public const string InvalidFormat = "Market.InvalidFormat";
    public const string UnsupportedMarket = "Market.UnsupportedMarket";
}