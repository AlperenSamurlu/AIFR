using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIFR.DbMigrator.Models
{
    public class Layer2RecipeImagesModel
    {
        public string Id { get; set; } = default!;
        public List<ImageItem> Images { get; set; } = default!;

        public class ImageItem
        {
            public string Id { get; set; } = default!;
            public string Url { get; set; } = default!;
        }
    }


}
