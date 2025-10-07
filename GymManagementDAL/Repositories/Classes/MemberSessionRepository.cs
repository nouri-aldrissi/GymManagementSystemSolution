using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementDAL.Repositories.Classes
{
    internal class MemberSessionRepository : IMemberSessionRepository
    {
        public readonly GymDbContext _dbcontext;
        public MemberSessionRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(MemberSession memberSession)
        {
            _dbcontext.MemberSessions.Add(memberSession);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int id)
        {
          var memberSession =  _dbcontext.MemberSessions.Find(id);
            if (memberSession is null) return 0;
            _dbcontext.MemberSessions.Remove(memberSession);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<MemberSession> GetAll() =>  _dbcontext.MemberSessions.ToList();

        public MemberSession? GetById(int id) =>  _dbcontext.MemberSessions.Find(id);


        public int Update(MemberSession memberSession)
        {
            if(memberSession is null) return 0;
            _dbcontext.MemberSessions.Update(memberSession);
            return _dbcontext.SaveChanges();
        }
    }
}
