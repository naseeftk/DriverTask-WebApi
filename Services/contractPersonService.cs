using System.Collections.Generic;
using Logisticstask.Models.Dtos;
using Logisticstask.Models.Entities;
using Logisticstask.Repositories;

namespace Logisticstask.Services
{
   

    public interface IcontractPersonService {
        Task<ResponseDto<object>> DeletePerson(int id);
        Task<ResponseDto<object>> EditContractPerson(int id, VendorcontactPersonUpdateDto dto);
        Task<ResponseDto<object>> addContractPerson(int vendorId, VendorcontactPersonAddDto dto);
        Task<ResponseDto<List<vendorPersonViewDto>>> GetContractPersonAll(string? name, string? mail, string? mobile);


    }

    public class contractPersonService: IcontractPersonService
    {
        private readonly IContractPersonRepo repo;
        public contractPersonService(IContractPersonRepo repo)
        {
            this.repo = repo;
        }

        public async Task<ResponseDto<object>> DeletePerson(int id)
        {
            try
            {

              var result=  await repo.GetById(id);
                if(result == null)
                {
                    throw  new KeyNotFoundException("No such person");
                }
                await repo.DeletePerson(id);
                return new ResponseDto<object> { Message="person deleted",statuscode=204 };

            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseDto<object>> EditContractPerson(int id, VendorcontactPersonUpdateDto dto)
        {
            try
            {

              var result=  await repo.GetById(id);
                if(result == null)
                {
                    throw  new KeyNotFoundException("No such person");
                }
                await repo.EditContractPerson(id,dto);
                return new ResponseDto<object> { Message = "person updated", statuscode = 204 };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
     
   public async Task<ResponseDto<object>> addContractPerson(int vendorId, VendorcontactPersonAddDto dto)
        {
            try
            {

            
                await repo.AddcontractPerson(vendorId, dto);
                return new ResponseDto<object> { Message = "person Added", statuscode = 201 };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
      public async  Task <ResponseDto<List<vendorPersonViewDto>>> GetContractPersonAll(string? name, string? mail, string? mobile)
        {

            try
            {


             var result=   await repo.GetContractPersonAll(name, mail,mobile);
                if(result == null || !result.Any())
                {
                    return new ResponseDto<List<vendorPersonViewDto>>
                    {
                        Message = "no such person",
                        statuscode = 200
                    };
                }
                var resultDto=result.Select(s=>new vendorPersonViewDto {Email=s.Email,mobileNumber=s.mobileNumber,Id=s.Id,Name=s.Name} ).ToList();

                return new ResponseDto<List<vendorPersonViewDto>> { Data= resultDto, Message = "person retrieved", statuscode = 200 };
            }
            catch (Exception ex)
            {
                throw;
            }

        }

    }
}
