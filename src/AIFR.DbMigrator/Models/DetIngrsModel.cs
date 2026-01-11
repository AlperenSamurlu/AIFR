using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIFR.DbMigrator.Models
{
    public class DetIngrsModel
    {
        public string Id { get; set; }
        public List<bool> Valid { get; set; }
        public List<IngredientModel> Ingredients { get; set; }

        public class IngredientModel
        {
            public string Text { get; set; }
        }
    }

}
