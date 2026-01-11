using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface
{
    public interface ICurrentUserAppService : IApplicationService
    {
        CurrentUserInfoDto GetInfo();
    }
}
