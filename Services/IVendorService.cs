using APBD_TEST.DTOs;
namespace APBD_TEST.Services;
public interface IVendorService
{
    Task<VendorResponse?> GetVendorAsync(string code);
    Task CreateVendorAsync(CreateVendorRequest request);
}