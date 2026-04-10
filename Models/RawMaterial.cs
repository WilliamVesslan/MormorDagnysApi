namespace MormorDagnysApi.Models;

public class RawMaterial
{
    public int Id { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // Samma råvara kan finnas hos flera leverantörer
    public List<SupplierRawMaterial> SupplierRawMaterials { get; set; } = new();
}