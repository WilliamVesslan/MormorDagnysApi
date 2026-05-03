namespace MormorDagnysApi.Dtos;

public class AddProductDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal PricePerPiece { get; set; }
    public decimal Weight { get; set; }
    public int PackageSize { get; set; }
    public DateTime BestBeforeDate { get; set; }
    public DateTime ManufactureDate { get; set; }
}