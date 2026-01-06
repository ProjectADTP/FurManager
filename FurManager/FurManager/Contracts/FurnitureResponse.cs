namespace FurManager.Contracts
{
    public record FurnitureResponse(
        Guid Id,
        string Name,
        string Description,
        decimal Price);
}
