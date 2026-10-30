using System;

namespace migApp.Shared.Messaging.IntegrationEvents.Pricing;

public sealed record PriceUpdatedIntegrationEvent(
    Guid PriceId,
    long CurrentPriceMinor,
    string Currency,
    long Version);