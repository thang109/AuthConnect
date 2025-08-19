using Core.Entities;
using Core.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repository
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }

        public User GetByEmail(string email)
        {
            return _dbSet.SingleOrDefault(x => x.UserEmail == email);
        }

        public bool UserExist(string email)
        {
            return _dbSet.Any(x => x.UserEmail == email);
        }
    }
}
