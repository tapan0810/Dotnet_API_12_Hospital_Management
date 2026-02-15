using Dotnet_API_12_.Entities.Dtos.HospitalDtos;

namespace Dotnet_API_12_.Services.HospitalServices
{
    public interface IHospitalService
    {
        public Task<List<GetAllHospitalDto>> GetAllHospital(int pageNumber,int pageSize);
        public Task<GetHospitalByIdDto?> GetHospitalById(int id);
        public Task<GetHospitalByIdDto?> CreateHospital(CreateHospitalDto hospital);
        public Task<bool> UpdateHospital(int id, UpdateHospitalDto hsopital);
        public Task<bool> DeleteHospital(int id);
    }
}
