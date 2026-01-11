using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIFR.Food.DTOs;
using AIFR.Food.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace AIFR.Food
{
    public class InstructionAppService : ApplicationService, IInstructionAppService
    {
        private readonly IRepository<Instruction, int> _instructionRepository;

        public InstructionAppService(IRepository<Instruction, int> instructionRepository)
        {
            _instructionRepository = instructionRepository;
        }

        [Authorize]
        public async Task<List<InstructionDto>> GetByRecipeIdAsync(string recipeId)
        {
            var queryable = await _instructionRepository.GetQueryableAsync();

            return await queryable
                .Where(x => x.RecipeId == recipeId)
                .OrderBy(x => x.StepOrder)
                .AsNoTracking()
                .Select(x => new InstructionDto
                {
                    Id = x.Id,
                    RecipeId = x.RecipeId,
                    StepOrder = x.StepOrder,
                    Text = x.Text
                })
                .ToListAsync();
        }
    }
}
