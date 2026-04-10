namespace MormorDagnysApi.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // En leverantör kan ha flera råvaror via kopplingstabellen
    public List<SupplierRawMaterial> SupplierRawMaterials { get; set; } = new();
}