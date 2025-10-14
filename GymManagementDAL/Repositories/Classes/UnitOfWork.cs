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
    public class UnitOfWork : IUnitOfWork  
    {
        public GymDbContext _dbContext ;

        public UnitOfWork(GymDbContext dbContext , ISessionRepository sessionRepository)
        {
            _dbContext = dbContext;
            this.sessionRepository = sessionRepository;
        }
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();

        public ISessionRepository sessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            //return new GenericRepository<TEntity>(_dbContext);
            var EntityType = typeof(TEntity);
            if (_repositories.ContainsKey(EntityType))
                return (IGenericRepository<TEntity>)_repositories[EntityType];

            var NewRepo = new GenericRepository<TEntity>(_dbContext);
            _repositories[EntityType] = NewRepo;
            return NewRepo;


        }

        public int SaveChanges()
        {
            return _dbContext.SaveChanges();
        }

    }
}
