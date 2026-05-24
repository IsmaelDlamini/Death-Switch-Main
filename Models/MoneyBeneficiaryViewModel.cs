using System.ComponentModel.DataAnnotations;

namespace WillCreate.Models
{
    public class MoneyBeneficiaryViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Relationship { get; set; }
        public int AllocationPercentage { get; set; }
    }

    public class AddBeneficiaryViewModel
    {
        [Required]
        public string FullName { get; set; }

        public string Relationship { get; set; }

        [Range(1, 100)]
        public int AllocationPercentage { get; set; }
    }
}
