   
    using System.ComponentModel.DataAnnotations.Schema;
    using WebApplicationJZ1.Models.Common;

    namespace WebApplicationJZ1.Models { 
        public class Product : BaseEntity
        {
            public string Name { get; set; }

            public decimal Price { get; set; }

            public string Description { get; set; }

            public string SKU { get; set; }

            public string ImageUrl { get; set; }

            [NotMapped]
            public IFormFile ImageFile { get; set; }

            public List<Category>? Categories { get; set; }

            public List<Tag>? Tags { get; set; }

            public List<Review>? Reviews { get; set; }
        }
    }