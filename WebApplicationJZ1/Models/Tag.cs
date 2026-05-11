using WebApplicationJZ1.Models.Common;

namespace WebApplicationJZ1.Models
{
    public class Tag : BaseEntity
    {
        public string Name { get; set; }

        public List<Product>? Products { get; set; }
    }
}
