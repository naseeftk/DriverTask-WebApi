using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;
using Logisticstask.AppDbContext;
using Logisticstask.Models.Dtos;
using Logisticstask.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Logisticstask.Repositories
{
    public interface IvendorRepo
    {
        Task updateVendor(int vendorID, vendorUpdateDto dto);
       Task addNewVendor(VendorAddDto dto);
        Task<Vendor> getVendorById(int id);
        Task deleteVendor(int id);
        Task<List<Vendor>> getAllVendor(string? state, string? city);

       


    }
    public class VendorRepo:IvendorRepo
    {
        private readonly LogisticsDbContext context;
        public VendorRepo(LogisticsDbContext context)
        {
            this.context = context;
        }

        public async  Task   addNewVendor( VendorAddDto dto)
        {
            var transaction =await  context.Database.BeginTransactionAsync();
            //Random random = new Random();
            //var vendorId=random.Next();
            try
            {
                var vendor = new Vendor { financeVendorId = dto.financeVendorId, pan = dto.pan,  vendorDescription = dto.vendorDescription, vendorGroupId = dto.vendorGroupId, vendorGroupName = dto.vendorGroupName };
               await context.Vendor.AddAsync(vendor);
                await context.SaveChangesAsync();
                var address=new VendorGeoService { ventorId = vendor.Id , Address1 =dto.Address.Address1,BuildingNumber= dto.Address.BuildingNumber,Address2= dto.Address.Address2,City= dto.Address.City,State= dto.Address.State,Streetname= dto.Address.Streetname,Zipcode= dto.Address.Zipcode };

                await context.VendorGeoService.AddAsync(address);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();

            }catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Vendor> getVendorById(int id)
        {
            try
            {

                var result = await context.Vendor.Include(x=>x.ContactPersons.Where(s=>s.isdeleted==false)).Include(x=>x.GeoService).FirstOrDefaultAsync(x=>x.Id==id);
                return result;

            }
            catch (Exception ex)
            {
                
                throw;
            }
        }  public async Task deleteVendor (int id)
        {
            try
            {

                var result = await context.Vendor.FirstOrDefaultAsync(x => x.Id == id);
                context.Remove(result);
                await context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                
                throw;
            }
        } 
        public async Task<List<Vendor>> getAllVendor(string?  state,string? city)
        {
            try
            {

                var result =  context.Vendor.Include(x=>x.ContactPersons.Where(c=>c.isdeleted==false)).Include(x=>x.GeoService).AsQueryable();
                if (!string.IsNullOrEmpty(state))
                {
                    result=result.Where(x=>x.GeoService.State.Contains(state));
                }            if (!string.IsNullOrEmpty(city))
                {
                    result=result.Where(x=>x.GeoService.City.Contains(city));
                }

                return await result.ToListAsync();
            }
            catch (Exception ex)
            {
                
                throw;
            }

         
        }
        public async  Task updateVendor(int vendorID, vendorUpdateDto dto)
        {
            try
            {
      
        var result = await context.Vendor.Include(x => x.GeoService).FirstOrDefaultAsync(x => x.Id == vendorID);
                result.pan=dto.pan??result.pan;
                result.vendorGroupName=dto.vendorGroupName??result.vendorGroupName;
                result.vendorGroupId = dto.vendorGroupId ?? result.vendorGroupId;
                result.financeVendorId=dto.financeVendorId??result.financeVendorId;
                result.vendorDescription= dto.vendorDescription ?? result.vendorDescription;
                result.GeoService.Address1 = dto.Address1 ?? result.GeoService.Address1;
                result.GeoService.Address2 = dto.Address2 ?? result.GeoService.Address2;
                result.GeoService.Streetname
                    = dto.Streetname ?? result.GeoService.Streetname;
                result.GeoService.BuildingNumber = dto.BuildingNumber ?? result.GeoService.BuildingNumber;
                result.GeoService.City = dto.City?? result.GeoService.City;
                result.GeoService.Zipcode = dto.Zipcode?? result.GeoService.Zipcode;
                result.GeoService.State = dto.State?? result.GeoService.State;

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
    }
}
