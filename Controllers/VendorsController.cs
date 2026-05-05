using APBD_TASK_7.Exceptions;
using APBD_TEST.DTOs;
using APBD_TEST.Exceptions;
using APBD_TEST.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_TEST.Controllers;

[ApiController]
[Route("api/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetVendor(string code)
    {
        var vendor = await _vendorService.GetVendorAsync(code);
        if (vendor is null)
        {
            return NotFound($"Vendor with code '{code}' was not found.");
        }

        return Ok(vendor);
    }

    [HttpPost]
    public async Task<IActionResult> CreateVendor([FromBody] CreateVendorRequest request)
    {
        try
        {
            await _vendorService.CreateVendorAsync(request);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ConflictException ex)
        {
            return Conflict(ex.Message);
        }

        return CreatedAtAction(nameof(GetVendor), new { code = request.Code }, null);
    }
}