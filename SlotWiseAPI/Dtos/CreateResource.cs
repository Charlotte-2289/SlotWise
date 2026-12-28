using System.ComponentModel.DataAnnotations;

namespace SlotWiseAPI.Dtos
{
    public class CreateResource
    {
        [Required(ErrorMessage ="Resource name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage ="Resource description is required")]
        [StringLength (300)]
        public string Description { get; set; }= string.Empty;
        [Required]
        public string Location { get; set;  } = string.Empty;

        public int? Capacity { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
    }
}
