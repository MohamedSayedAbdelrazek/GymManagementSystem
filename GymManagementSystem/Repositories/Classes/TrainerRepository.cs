using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace GymManagementSystem.Repositories.Classes
{
    public class TrainerRepository :GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbcontext) : base(dbcontext)
        {
        }
    }
}
