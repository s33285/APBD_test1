namespace APBD_TEST.DTOs;
public class VendorProductResponse
{
    public int Id {get; set;}
    public string Name {get; set;} = null!;
    public string? Description {get; set;}
    public decimal StickerPrice {get; set;}
    public VendorProductTypeResponse ProductType {get; set;} = null!;
    public VendorMakerResponse Maker {get; set;} = null!;
    public VendorOfferResponse VendorOffer {get; set;} = null!;
}