using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.ViewModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Address Address { get; set; } = default!;
        public Specialties Specialties { get; set; }
        public string FullAddress => $"{Address.BuildingNumber}, {Address.Street}, {Address.City}";

    }
}
