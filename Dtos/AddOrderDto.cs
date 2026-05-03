namespace MormorDagnysApi.Dtos;

public class AddOrderDto
{
    public DateTime OrderDate { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public List<AddOrderItemDto> OrderItems { get; set; } = new();
}