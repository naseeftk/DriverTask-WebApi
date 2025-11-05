using Logisticstask.AppDbContext;
using Logisticstask.Models.Dtos;
using Logisticstask.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Logisticstask.Repositories
{
    public interface IContractPersonRepo
    {
        Task AddcontractPerson(int vendorId, VendorcontactPersonAddDto dto);
        Task EditContractPerson(int id, VendorcontactPersonUpdateDto dto);
        Task<VendorContactPerson> GetById(int id);
        Task<List<VendorContactPerson>> GetContractPersonAll(string? name, string? mail, string? mobile);

        Task DeletePerson(int id);
    }
    public class ContractPersonRepo: IContractPersonRepo
    {
        private readonly LogisticsDbContext context;
        public ContractPersonRepo(LogisticsDbContext context)
        {
            this.context = context;
        }
        public async Task AddcontractPerson(int vendorId, VendorcontactPersonAddDto dto)
        {
            try
            {
               var person=new VendorContactPerson { Email = dto.Email,mobileNumber=dto.mobileNumber,vendorId=vendorId,Name=dto.Name };
               await context.VendorContactPerson.AddAsync(person);
                await context.SaveChangesAsync();


            }catch (Exception ex)
            {
                throw;
            }
        }  public async Task EditContractPerson(int id, VendorcontactPersonUpdateDto dto)
        {
            try
            {



                var result = await context.VendorContactPerson.FirstAsync(x => x.Id == id);
                result.mobileNumber=dto.mobileNumber??result.mobileNumber;
                result.Email=dto.Email??result.Email;
                result.Name=dto.Name??result.Name;

                await context.SaveChangesAsync();


            }catch (Exception ex)
            {
                throw;
            }
        } 
        public async Task<VendorContactPerson> GetById(int id)
        {
            try
            {
             
              
              var result=await context.VendorContactPerson.FirstOrDefaultAsync(x => x.Id==id && x.isdeleted==false);   
                return result;

             

            }
            catch (Exception ex)
            {
                throw;
            }
        }  
        public async        Task DeletePerson(int id)
        {
            try
            {
             
              
              var result=await context.VendorContactPerson.FirstOrDefaultAsync(x => x.Id==id && x.isdeleted==false);  
                
                 result.isdeleted =true;
                await context.SaveChangesAsync();


            }catch (Exception ex)
            {
                throw;
            }
        }  public async Task<List<VendorContactPerson>> GetContractPersonAll(string? name,string?mail,string?mobile)
        {
            try
            {
                var result = context.VendorContactPerson.Where(x=>x.isdeleted==false).AsQueryable();

                if (!string.IsNullOrEmpty(name))
                {
                    result=result.Where(x => x.Name.Contains(name));
                }
              if (!string.IsNullOrEmpty(mail))
                {
                    result=result.Where(x => x.Email.Contains(mail));
                }
              if (!string.IsNullOrEmpty(mobile))
                {
                    result=result.Where(x => x.mobileNumber.Contains(mobile));
                }
          
                return await result.ToListAsync();



            }catch (Exception ex)
            {
                throw;
            }
        }
    }
}
