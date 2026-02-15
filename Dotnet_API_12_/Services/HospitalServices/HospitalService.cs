using Dotnet_API_12_.Data;
using Dotnet_API_12_.Entities.Dtos.HospitalDtos;
using Dotnet_API_12_.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet_API_12_.Services.HospitalServices
{
    public class HospitalService(HospitalContextDb _context) : IHospitalService
    {
        public async Task<GetHospitalByIdDto?> CreateHospital(CreateHospitalDto hospital)
        {
            if (hospital is null)
                return null;

            var hos = new Hospital
            {
                HospitalName = hospital.HospitalName,
                HospitalPhoneNumber = hospital.HospitalPhoneNumber,
                EmailAdress = hospital.EmailAdress,
                Location = hospital.Location
            };

            _context.Hospitals.Add(hos);
            await _context.SaveChangesAsync();

            return new GetHospitalByIdDto
            {
                HospitalId = hos.HospitalId,
                HospitalName = hos.HospitalName,
                HospitalPhoneNumber = hos.HospitalPhoneNumber,
                EmailAdress = hos.EmailAdress,
                Location = hos.Location
            };
        }

        public async Task<bool> DeleteHospital(int id)
        {
            var hospital = await _context.Hospitals.FirstOrDefaultAsync(x => x.HospitalId  == id);

            if (hospital is null)
                return false;

            _context.Hospitals.Remove(hospital);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<GetAllHospitalDto>> GetAllHospital(int pageNumber,int pageSize)
        {
            return await _context.Hospitals
                .OrderBy(x =>x.HospitalId)
                .Skip((pageNumber-1)*pageSize)
                .Take(pageSize)
                .Select(s => new GetAllHospitalDto
            {
                HospitalName = s.HospitalName,
                EmailAdress = s.EmailAdress

            }).ToListAsync();
        }

        public async Task<GetHospitalByIdDto?> GetHospitalById(int id)
        {
            return await _context.Hospitals.
                Where(x => x.HospitalId == id)
                .Select(s => new GetHospitalByIdDto
                {
                    HospitalId = s.HospitalId,
                    HospitalName = s.HospitalName,
                    HospitalPhoneNumber = s.HospitalPhoneNumber,
                    EmailAdress = s.EmailAdress,
                    Location = s.Location

                }).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateHospital(int id, UpdateHospitalDto hsopital)
        {
            if (hsopital is null)
                return false;

            var hos = await _context.Hospitals.FirstOrDefaultAsync(x => x.HospitalId == id);

            if(hos is null)
                return false;

            hos.HospitalName = hsopital.HospitalName;
            hos.HospitalPhoneNumber = hsopital.HospitalPhoneNumber;
            hos.EmailAdress = hsopital.EmailAdress;
            hos.Location = hsopital.Location;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
