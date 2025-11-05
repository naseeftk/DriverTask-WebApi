using Logisticstask.Models.Dtos;
using Logisticstask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Logisticstask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {


        

        private readonly IcontractPersonService service;
            public PersonController(IcontractPersonService service)
            {
                this.service = service;
            }

            [HttpDelete]
            public async Task<IActionResult> DeletePerson(int id)
            {
                var result = await service.DeletePerson(id);
            return StatusCode(result.statuscode, result);

            } [HttpPut]
            public async Task<IActionResult> EditContractPerson(int id, VendorcontactPersonUpdateDto dto)
            {
                var result = await service.EditContractPerson(id,dto);
            return StatusCode(result.statuscode, result);

            } [HttpPost]
            public async Task<IActionResult> addContractPerson(int vendorId, VendorcontactPersonAddDto dto)
            {
                var result = await service.addContractPerson(vendorId,dto);
            return StatusCode(result.statuscode, result);

            } [HttpGet]
            public async Task<IActionResult> GetContractPersonAll(string? name, string? mail, string? mobile)
            {
                var result = await service.GetContractPersonAll(name,mail,mobile);
            return StatusCode(result.statuscode, result);

            }
        }

    } 