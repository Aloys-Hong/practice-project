using System.ComponentModel.DataAnnotations;

namespace NZWalks.API.Models.Dto
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MaxLength(100, ErrorMessage = "the maximum characters of Code should be 100")]
        [MinLength(1, ErrorMessage = "the minimum characters of Code should be 1")]
        public string Name { get; set; }

        [Required]
        [MaxLength(5, ErrorMessage = "the maximum characters of Code should be 5")]
        [MinLength(1, ErrorMessage = "the minimum characters of Code should be 1")]
        public string Code { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
