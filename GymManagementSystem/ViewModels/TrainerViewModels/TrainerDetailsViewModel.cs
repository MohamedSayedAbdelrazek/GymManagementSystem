namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerDetailsViewModel:TrainerViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string Gender { get; set; } = default!;
        public string HireDate { get; set; } = default!;

    }
}
