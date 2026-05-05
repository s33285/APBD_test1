using System.ComponentModel.DataAnnotations;
namespace APBD_TEST.DTOs;
public class CreateVendorProductRequest
{
    [Required]
    public int Id {get; set;}
    [Required]
    [Range(0, int.MaxValue)]
    public int Amount {get; set;}
    [Required]
    [Range(0.0, double.MaxValue)]
    public decimal PricePerUnit {get; set;}
}