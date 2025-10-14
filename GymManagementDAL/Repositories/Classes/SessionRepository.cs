using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session> , ISessionRepository
    {
        private readonly GymDbContext _dbcontext;
        public SessionRepository(GymDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategories()
        {
            return _dbcontext.Sessions
                  .Include(s => s.SessionsTrainer)
                  .Include(s => s.Category)
                  .ToList();
        }

        public int GetCountOfBookSlots(int sessionId)
        {
            return _dbcontext.MemberSessions
                .Count(ms => ms.SessionId == sessionId );
        }

        public Session? GetSessionByIdWithTrainerAndCategories(int sessionId)
        {
            return _dbcontext.Sessions
                .Include(s => s.SessionsTrainer)
                .Include(s => s.Category)
                .FirstOrDefault(s => s.Id == sessionId);

        }
    }
}
