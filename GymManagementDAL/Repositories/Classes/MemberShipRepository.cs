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
    internal class MemberShipRepository : IMemberShipRepository
    {
        public readonly GymDbContext _dbcontext;
        public MemberShipRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(MemberShip memberShip)
        {
           _dbcontext.MemberShips.Add(memberShip);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int id)
        {
            var memberShip = _dbcontext.MemberShips.Find(id);
            if (memberShip is null) return 0;
            _dbcontext.MemberShips.Remove(memberShip);
            return _dbcontext.SaveChanges();

        }

        public IEnumerable<MemberShip> GetAll() =>_dbcontext.MemberShips.ToList();

        public MemberShip? GetById(int id) => _dbcontext.MemberShips.Find(id);
        public int Update(MemberShip memberShip)
        {
            if (memberShip is null) return 0;
            _dbcontext.MemberShips.Update(memberShip);
            return _dbcontext.SaveChanges();

        }
    }
}
