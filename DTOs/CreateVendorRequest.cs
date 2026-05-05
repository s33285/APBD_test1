using System.ComponentModel.DataAnnotations;
namespace APBD_TEST.DTOs;
public class CreateVendorRequest
{
    [Required]
    public string Code {get; set;} = null!;
    [Required]
    public string Name {get; set;} = null!;
    public List<CreateVendorProductRequest> Products { get; set;} = new();
}