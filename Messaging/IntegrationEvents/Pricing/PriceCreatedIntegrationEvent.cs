using System;

namespace migApp.Shared.Messaging.IntegrationEvents.Pricing;

public sealed record PriceCreatedIntegrationEvent(
    Guid PriceId,
    Guid ProductVariantId,
    bool IsBase,
    long CurrentPriceMinor,
    string Currency,
    long Version);