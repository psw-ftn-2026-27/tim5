namespace Payment.Application.UsageReporting;

public sealed record UsageProductReadItemDto(Guid EntityId, string Name, int Price);
