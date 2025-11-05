using Logisticstask.Models.Dtos;
using Logisticstask.Models.Entities;
using Logisticstask.Repositories;

namespace Logisticstask.Services
{
    public interface IVendorService 
    {
        Task<ResponseDto<List<vendorViewDto>>> getAllVendor(string? state, string? city);
        Task<ResponseDto<vendorViewDto>> getVendorById(int id);
        Task<ResponseDto<object>> addNewVendor(VendorAddDto dto);
        Task<ResponseDto<object>> updateVendor(int vendorID, vendorUpdateDto dto);
        Task<ResponseDto<object>> deleteVendor(int id);


    }

    public class VendorService: IVendorService
    {

       


        private readonly IvendorRepo repo;
        public VendorService(IvendorRepo _repo)
        {
            repo = _repo;
        }

        public async Task<ResponseDto<List<vendorViewDto>>> getAllVendor(string? state, string? city)
        {
            try
            {
      
        var result=await repo.getAllVendor(state, city);
                if(result == null|| !result.Any())
                {
                    return new ResponseDto<List<vendorViewDto>> { Message = "No Such vendor found", statuscode = 200 };
                }
                var dto = result.Select(x => new vendorViewDto { Zipcode = x.GeoService.Zipcode, State = x.GeoService.State, City = x.GeoService.City, Streetname = x.GeoService.Streetname, BuildingNumber = x.GeoService.BuildingNumber, Address2 = x.GeoService.Address2, Address1 = x.GeoService.Address1, vendorGroupId = x.vendorGroupId, vendorGroupName = x.vendorGroupName, financeVendorId = x.financeVendorId, vendorDescription = x.vendorDescription, pan = x.pan, vendorId = x.Id, Persons = x.ContactPersons.Select(s => new vendorPersonViewDto { Id = s.Id, Email = s.Email, mobileNumber = s.mobileNumber, Name = s.Name }).ToList() }).ToList();

                return new ResponseDto<List<vendorViewDto>> { Message = "vendor successfully ", statuscode = 200 ,Data=dto };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
 public async  Task<ResponseDto<vendorViewDto>> getVendorById(int id)
        {
            try
            {
                var result=await repo.getVendorById(id);
                if(result == null)
                {
                    throw new KeyNotFoundException("No vendor found");
                }
                var dto=new vendorViewDto { Address1=result.GeoService.Address1, Address2 = result.GeoService.Address2, BuildingNumber = result.GeoService.BuildingNumber, City = result.GeoService.City, State = result.GeoService.State,Streetname = result.GeoService.Streetname,Zipcode= result.GeoService.Zipcode,financeVendorId=result.financeVendorId,vendorGroupId=result.vendorGroupId,pan=result.pan,vendorDescription=result.vendorDescription,vendorGroupName=result.vendorGroupName,vendorId=result.Id,Persons=result.ContactPersons.Select(s=>new vendorPersonViewDto { Email=s.Email,Id=s.Id,mobileNumber=s.mobileNumber,Name=s.Name}) .ToList()};
                return new ResponseDto<vendorViewDto> { Data=dto,Message="vendor fetachedd sucess",statuscode=200 };
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<ResponseDto<object>>  addNewVendor(VendorAddDto dto)
        {
            try
            {
               await repo.addNewVendor( dto);
                return new ResponseDto<object> { Message = "new vendor created", statuscode = 201 };

            }
            catch (Exception ex)
            {
                throw;
            }
        } 
        public async Task<ResponseDto<object>> updateVendor(int vendorID, vendorUpdateDto dto)
        {
            try
            {  var result = await repo.getVendorById(vendorID);
                if(result == null)
                {
                    throw new KeyNotFoundException("No vendor found");
                }
               await repo.updateVendor(vendorID, dto);
                return new ResponseDto<object> { Message = " vendor Update", statuscode = 204 };

            }
            catch (Exception ex)
            {
                throw;
            }
        }   
        public async Task<ResponseDto<object>> deleteVendor(int id)
        {
            try
            {  var result = await repo.getVendorById(id);
                if(result == null)
                {
                    throw new KeyNotFoundException("No vendor found");
                }
               await repo.deleteVendor(id);
                return new ResponseDto<object> { Message = " vendor deleted", statuscode = 204 };

            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
