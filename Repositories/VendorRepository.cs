using APBD_TEST.DTOs;

namespace APBD_TEST.Repositories;

public interface IVendorRepository
{
    Task<VendorResponse?> GetVendorAsync(string code);
    Task CreateVendorAsync(CreateVendorRequest request);
}
