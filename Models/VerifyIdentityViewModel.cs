using System.ComponentModel.DataAnnotations;

namespace WillCreate.Models
{
    public class VerifyIdentityViewModel
    {
        [Required]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "A valid South African ID must be exactly 13 digits.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "ID must contain numbers only.")]
        public string NationalIdNumber { get; set; }

        public int CurrentStep { get; set; } = 1; // Step 1: ID number, Step 2: Face scan, Step 3: Biometric
    }
}