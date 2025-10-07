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
    internal class TrainerRepository : ITrainerRepository
    {
        public readonly GymDbContext _dbcontext;
        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(Trainer trainer)
        {
            _dbcontext.Trainers.Add(trainer);
            return _dbcontext.SaveChanges();

        }

        public int Delete(int id)
        {
            var Trainer =  _dbcontext.Trainers.Find(id);
            if (Trainer is null) return 0;
            _dbcontext.Trainers.Remove(Trainer);
            return _dbcontext.SaveChanges();

        }

        public IEnumerable<Trainer> GetAll() =>   _dbcontext.Trainers.ToList();


        public Trainer? GetById(int id) =>  _dbcontext.Trainers.Find(id);

        public int Update(Trainer trainer)
        {
            _dbcontext.Trainers.Update(trainer);
            return _dbcontext.SaveChanges();

        }
    }
}
