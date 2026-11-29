using MYAcademy_StayholmProject.Dtos.HouseDtos;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHouseAsync();
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsync(UpdateHouseDto updateHouseDto);

        Task DeleteHouseAsync(string id);
        Task<GetByIdHouseDto> GetHouseByIdAsync(string id);

    }
}
