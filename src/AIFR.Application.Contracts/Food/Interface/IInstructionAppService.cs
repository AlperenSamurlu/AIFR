using System.Collections.Generic;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using Volo.Abp.Application.Services;

namespace AIFR.Food.Interface
{
    public interface IInstructionAppService : IApplicationService
    {
        Task<List<InstructionDto>> GetByRecipeIdAsync(string recipeId);
    }
}
