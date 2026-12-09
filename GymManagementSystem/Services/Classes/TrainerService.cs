using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Trainers;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOld = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOld)
                return false;

            bool EmailExists =await _trainerRepository.AnyAsync(t => t.Email == model.Email,ct);
            if (EmailExists)
                return false;

            bool PhoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone,ct);
            if (PhoneExists)
                return false;

            var trainer = _mapper.Map<CreateTrainerViewModel, Trainer>(model);

            return await _trainerRepository.AddAsync(trainer, ct);
            
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainersAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers) ;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, false, ct);
            if (trainer is null)
                return null;
            return _mapper.Map<Trainer, TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id,false,ct);
            if (trainer is null)
                return null;
            return _mapper.Map<Trainer, UpdateTrainerViewModel>(trainer);
        }
    }
}
