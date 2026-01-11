using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIFR.DbMigrator.Models
{
    public class Layer1RecipeModel
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Url { get; set; }
        public string? Partition { get; set; }
        public List<IngredientModel> Ingredients { get; set; }
        public List<InstructionModel> Instructions { get; set; }

        public class IngredientModel
        {
            public string Text { get; set; }
        }

        public class InstructionModel
        {
            public string Text { get; set; }
        }
    }

}
