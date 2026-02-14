namespace Dotnet_API_12_.Entities.Dtos.HospitalDtos
{
    public class GetHospitalByIdDto
    {
        public int HospitalId { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string HospitalPhoneNumber { get; set; } = string.Empty;
        public string EmailAdress { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}
