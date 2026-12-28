using System.ComponentModel.DataAnnotations;

namespace SlotWiseAPI.Dtos
{
    public class UpdateResourceCategory
    {
        [Required (ErrorMessage ="Category Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;
    }
}
