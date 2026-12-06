using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Members
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member model, CancellationToken ct = default)
        {
            model.Photo = "avatar01";
             _dbContext.Members.Add(model);
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default)
            =>  await _dbContext.Members.AnyAsync(expression, ct);

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression,bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = _dbContext.Members;
            if (!tracking)
                query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
            =>  await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,DateTime now,  CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Include(m => m.MemberSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == id,ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
