using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Entities;

namespace GymManagementDAL.Repositories.Interfaces
{
    public interface IGenericRepository <TEntity> where TEntity : BaseEntity , new()
    {
        // Get All
        IEnumerable<TEntity> GetAll(Func<TEntity , bool>? condition = null );
        // Get By Id
        TEntity? GetById(int id);
        // Add
        void Add(TEntity entity);
        // Update
        void Update(TEntity entity);
        // Delete
        void Delete(TEntity entity);

    }
}
