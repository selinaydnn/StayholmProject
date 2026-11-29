using MYAcademy_StayholmProject.Dtos.AppUserDtos;

namespace MYAcademy_StayholmProject.Services.Abstract
{
    public interface IAppUserService
    {
        Task<List<ResultAppUserDtos>> GetAllAppUsersAsync();
        Task CreateAppUserAsync(UpdateAppUserDtos createAppUserDto);
        Task UpdateAppUserAsync(UpdateAppUserDtos updateAppUserDto);
        Task DeleteAppUserAsync(string id);
        Task<GetByIdAppUserDtos> GetByIdAppUserAsync(string id);




    }
}
