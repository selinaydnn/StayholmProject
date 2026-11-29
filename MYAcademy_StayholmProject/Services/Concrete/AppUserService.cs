using MYAcademy_StayholmProject.Dtos.AppUserDtos;
using MYAcademy_StayholmProject.Services.Abstract;

namespace MYAcademy_StayholmProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        public Task CreateAppUserAsync(UpdateAppUserDtos createAppUserDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ResultAppUserDtos>> GetAllAppUsersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<GetByIdAppUserDtos> GetByIdAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAppUserAsync(UpdateAppUserDtos updateAppUserDto)
        {
            throw new NotImplementedException();
        }
    }
}
