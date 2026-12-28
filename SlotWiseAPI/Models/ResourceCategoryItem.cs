namespace SlotWiseAPI.Models
{
    public class ResourceCategoryItem
    {
        public Guid CategoryId { get; set; }

        public string Name { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;

        //Navigation property for Resources
        public ICollection<ResourceItem> resources { get; set; }= new List<ResourceItem>();
    }
}
