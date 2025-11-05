using Logisticstask.Models.Dtos;
using Logisticstask.Repositories;
using Logisticstask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Logisticstask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService service;
        public VendorController(IVendorService repo)
        {
            service = repo;
        }


        [HttpGet]
        public async Task<IActionResult> getAllVendor(string? state, string? city)
        {
            var result = await service.getAllVendor(state,city);
            return StatusCode(result.statuscode, result);

        }
       [HttpGet("Id")]
        public async Task<IActionResult> getVendorById(int id)
        {
            var result = await service.getVendorById(id);
            return StatusCode(result.statuscode, result);

        }    [HttpPost]
        public async Task<IActionResult> addNewVendor(VendorAddDto dto)
        {
            var result = await service.addNewVendor(dto);
            return StatusCode(result.statuscode, result);

        }   [HttpPut]
        public async Task<IActionResult> updateVendor(int vendorID, vendorUpdateDto dto)
        {
            var result = await service.updateVendor(vendorID,dto);
            return StatusCode(result.statuscode, result);

        }  [HttpDelete]
        public async Task<IActionResult> deleteVendor(int id)
        {
            var result = await service.deleteVendor(id);
            return StatusCode(result.statuscode, result);

        }
    }
}
