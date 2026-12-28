using SlotWiseAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Versioning;

namespace SlotWiseAPI.Dtos
{
    public class UpdateResource
    {
        [Required(ErrorMessage ="Resource name is required.............")]
        [StringLength(100)]
        public string Name { get; set; }=string.Empty;
        [Required(ErrorMessage ="Resource Description is required.........")]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage ="Location of resource is required.........")]
        public string Location { get; set; } = string.Empty;

        [Range(1,1000,ErrorMessage ="Capacity must be between 1 and 1000")]
        public int? Capacity { get; set; }

        [Required]
        public ResourceStatus Status { get; set; }
    }
}
