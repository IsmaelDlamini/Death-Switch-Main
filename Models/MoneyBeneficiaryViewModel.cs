using System.ComponentModel.DataAnnotations;

namespace WillCreate.Models
{
    public class MoneyBeneficiaryViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Relationship { get; set; }
        public int AllocationPercentage { get; set; }
        public string NationalIdNumber { get; set; }
        public string ContactNumber { get; set; }
        public string BankName { get; set; }
        public string AccountType { get; set; }
        public string AccountNumber { get; set; }
    }

    public class AddBeneficiaryViewModel
    {
        [Required]
        public string FullName { get; set; }

        public string Relationship { get; set; }

        [Range(1, 100)]
        public int AllocationPercentage { get; set; }

        [Required]
        [StringLength(13, MinimumLength = 13, ErrorMessage = "SA ID must be exactly 13 digits.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "ID must contain numbers only.")]
        public string NationalIdNumber { get; set; }

        [Required]
        [Phone]
        public string ContactNumber { get; set; }

        [Required]
        public string BankName { get; set; }

        [Required]
        public string AccountType { get; set; }

        [Required]
        [StringLength(16, MinimumLength = 6, ErrorMessage = "Enter a valid account number.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Account number must contain numbers only.")]
        public string AccountNumber { get; set; }
    }
}
