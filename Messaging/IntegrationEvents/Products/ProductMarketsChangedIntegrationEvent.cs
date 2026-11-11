using System;
using System.Collections.Generic;

namespace migApp.Shared.Messaging.IntegrationEvents.Products;

public sealed record ProductMarketsChangedIntegrationEvent(
    Guid ProductId,
    IReadOnlyList<string> Markets,
    IReadOnlyList<string> AddedMarkets,
    IReadOnlyList<string> RemovedMarkets,
    long Version);