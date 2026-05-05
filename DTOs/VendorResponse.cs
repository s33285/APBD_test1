namespace APBD_TEST.DTOs;

public class VendorResponse
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public List<VendorProductResponse> Products { get; set; } = new();
}
