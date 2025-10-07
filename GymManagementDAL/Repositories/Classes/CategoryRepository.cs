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
    internal class CategoryRepository : ICategoryRepository
    {
        public readonly GymDbContext _dbcontext;
        public CategoryRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(Category category)
        {
          _dbcontext.Categories.Add(category);
            return _dbcontext.SaveChanges();
        }

        public int Delete(int id)
        {
            var category = _dbcontext.Categories.Find(id);
            if (category is null) return 0;
            _dbcontext.Categories.Remove(category);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<Category> GetAll() => _dbcontext.Categories.ToList();

        public Category? GetById(int id) => _dbcontext.Categories.Find(id);

        public int Update(Category category)
        {
         if (category is null) return 0;
            _dbcontext.Categories.Update(category);
            return _dbcontext.SaveChanges();
        }
    }
}
