using Volo.Abp.Application.Services;
using Volo.Abp.Users;
using AIFR.Food.Interface;
using AIFR.Food.DTOs;

namespace AIFR.Food
{
    public class CurrentUserAppService : ApplicationService, ICurrentUserAppService
    {
        private readonly ICurrentUser _currentUser;

        public CurrentUserAppService(ICurrentUser currentUser)
        {
            _currentUser = currentUser;
        }

        public CurrentUserInfoDto GetInfo()
        {
            return new CurrentUserInfoDto
            {
                Name = _currentUser.Name ?? _currentUser.UserName ?? "Guest"
            };
        }
    }
}
