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
    internal class PlanRepository : IPlanRepository
    {
        public readonly GymDbContext _dbcontext;
        public PlanRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(Plan plan)
        {
            _dbcontext.Plans.Add(plan);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int id)
        {
          var plan =  _dbcontext.Plans.Find(id);
            if (plan is null) return 0;
            _dbcontext.Plans.Remove(plan);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Plan> GetAll() =>   _dbcontext.Plans.ToList();

        public Plan? GetById(int id) =>  _dbcontext.Plans.Find(id);

        public int Update(Plan plan)
        {
           if (plan is null) return 0;
            _dbcontext.Plans.Update(plan);
            return _dbcontext.SaveChanges();
        }
    }
}
