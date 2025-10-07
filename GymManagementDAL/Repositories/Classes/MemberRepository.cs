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
    internal class MemberRepository : IMemberRepository
    {
        public readonly GymDbContext _dbcontext;

        //private readonly GymDbContext _dbcontext = new GymDbContext();
        public MemberRepository(GymDbContext dbcontext) 
        {
            _dbcontext = dbcontext;
        }


        public int Add(Member member) 
        {
            _dbcontext.Members.Add(member);
            return _dbcontext.SaveChanges();

        }

        public int Delete(int id)
        {
            var member = _dbcontext.Members.Find(id);
            if (member is null) return 0;

            _dbcontext.Members.Remove(member);
            return _dbcontext.SaveChanges();
            
        }

        public IEnumerable<Member> GetAll() => _dbcontext.Members.ToList();

        public Member? GetById(int id) => _dbcontext.Members.Find(id);


        public int Update(Member member)
        {
            _dbcontext.Members.Update(member);
            return _dbcontext.SaveChanges();
        }
    }
}
