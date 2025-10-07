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
    internal class HealthRecordRepository : IHealthRecordRepository
    {
        public readonly GymDbContext _dbcontext;
        public HealthRecordRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(HealthRecord healthRecord)
        {
            _dbcontext.HealthRecords.Add(healthRecord); 
            return _dbcontext.SaveChanges();
        }

        public int Delete(int id)
        {
           var healthRecord =  _dbcontext.HealthRecords.Find(id);
            if (healthRecord is null) return 0;
            _dbcontext.HealthRecords.Remove(healthRecord);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<HealthRecord> GetAll() => _dbcontext.HealthRecords.ToList(); 


        public HealthRecord? GetById(int id) => _dbcontext.HealthRecords.Find(id);


        public int Update(HealthRecord healthRecord)
        {
            if (healthRecord is null) return 0;
            _dbcontext.HealthRecords.Update(healthRecord);
            return _dbcontext.SaveChanges();
        }
    }
}
