using APBD_TEST.DTOs;
using APBD_TEST.Repositories;

namespace APBD_TEST.Services;

public class VendorService : IVendorService
{
    private readonly IVendorRepository _vendorRepository;

    public VendorService(IVendorRepository vendorRepository)
    {
        _vendorRepository = vendorRepository;
    }

    public Task<VendorResponse?> GetVendorAsync(string code)
    {
        return _vendorRepository.GetVendorAsync(code);
    }

    public Task CreateVendorAsync(CreateVendorRequest request)
    {
        return _vendorRepository.CreateVendorAsync(request);
    }
}