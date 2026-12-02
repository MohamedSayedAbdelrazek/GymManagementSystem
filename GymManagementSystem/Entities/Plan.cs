using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Entities
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Description is Required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Description must be between 5 and 200")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Duration Days Required")]
        [Range(1,365,ErrorMessage = "DurationDays must be between 1 and 365")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Required")]
        [Range(0.1, 10000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        #region Relationships
        public ICollection<Membership> PlanSubscriptions { get; set; } = new List<Membership>();
        #endregion
    }
}
